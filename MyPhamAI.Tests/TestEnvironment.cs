using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MyPhamAI.Data;
using MyPhamAI.Models;
using MyPhamAI.Services;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Tests;

// Each test owns a fresh relational database. No appsettings, Azure or real credentials.
internal sealed class TestEnvironment : IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    public ApplicationDbContext Db { get; }
    public const string Password = "TestOnly!2026";
    public TestEnvironment()
    {
        connection.Open();
        Db = new(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options);
        Db.Database.EnsureCreated();
        var customer = new NguoiDung { Id = 1, TenDangNhap = "khach_test", Email = "khach@example.test" };
        customer.MatKhauMaHoa = new Microsoft.AspNetCore.Identity.PasswordHasher<NguoiDung>()
            .HashPassword(customer, Password);
        Db.AddRange(customer, new NguoiDung { Id = 2, TenDangNhap = "nhanvien_test",
            Email = "nv@example.test", MatKhauMaHoa = "unused", VaiTro = "NhanVien" });
        Db.Add(new SanPham { Id = 1, MaSanPham = "SP01", MaVach = "8930000000001",
            TenSanPham = "Kem dưỡng thử nghiệm", DuongDan = "kem-duong-test", GiaBan = 100000,
            DanhMuc = new DanhMuc { Id = 1, TenDanhMuc = "Dưỡng ẩm", DuongDan = "duong-am" },
            ThuongHieu = new ThuongHieu { Id = 1, TenThuongHieu = "Test Brand", DuongDan = "test-brand" } });
        Db.Add(new Kho { Id = 1, MaKho = "K01", TenKho = "Kho kiểm thử" });
        Db.Add(new NhaCungCap { Id = 1, MaNhaCungCap = "NCC01", TenNhaCungCap = "NCC kiểm thử" });
        Db.Add(new LoSanPham { Id = 1, SanPhamId = 1, NhaCungCapId = 1, SoLo = "LO01",
            HanSuDung = DateTime.Today.AddYears(1), SoLuongNhap = 10, GiaNhap = 60000 });
        Db.Add(new TonKho { Id = 1, KhoId = 1, LoSanPhamId = 1, SoLuong = 10 });
        Db.Add(new DiaChiGiaoHang { Id = 1, NguoiDungId = 1, HoTenNguoiNhan = "Khách kiểm thử",
            SoDienThoai = "0900000000", TinhThanh = "TP HCM", QuanHuyen = "Quận thử nghiệm",
            PhuongXa = "Phường thử nghiệm", DiaChiChiTiet = "01 Đường kiểm thử" });
        Db.SaveChanges();
        Db.ChangeTracker.Clear();
    }
    public GioHangService Cart => new(Db);
    public DatHangService Orders => new(Db, NullLogger<DatHangService>.Instance);
    public PhieuNhapQuanTriService Imports => new(Db, NullLogger<PhieuNhapQuanTriService>.Instance);
    public PhieuXuatQuanTriService Exports => new(Db, NullLogger<PhieuXuatQuanTriService>.Instance);
    public async Task<int> CreateOrder()
    {
        Xunit.Assert.Null(await Cart.ThemAsync(1, 1, 2));
        var result = await Orders.TaoDonAsync(1, new DatHangViewModel { DiaChiGiaoHangId = 1 });
        Xunit.Assert.Null(result.Loi);
        return result.DonHangId!.Value;
    }
    public int Stock()
    {
        Db.ChangeTracker.Clear();
        return Db.TonKhos.Sum(x => x.SoLuong);
    }
    public void Dispose() { Db.Dispose(); connection.Dispose(); }
    public static IConfiguration Config(params (string Key, string Value)[] items) =>
        new ConfigurationBuilder().AddInMemoryCollection(items.Select(x =>
            new KeyValuePair<string, string?>(x.Key, x.Value))).Build();
    public static void Prepare(Controller controller, IServiceProvider? services = null)
    {
        var http = new DefaultHttpContext();
        if (services is not null) http.RequestServices = services;
        var action = new ActionContext(http, new RouteData(), new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor());
        controller.ControllerContext = new ControllerContext(action);
        controller.Url = new UrlHelper(action);
        controller.TempData = new TempDataDictionary(http, new MemoryTempData());
    }
    private sealed class MemoryTempData : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}

internal sealed class AiHttpHandler(HttpStatusCode status, string answer) : HttpMessageHandler
{
    public string? RequestBody { get; private set; }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        RequestBody = await request.Content!.ReadAsStringAsync(ct);
        // Simulated provider boundary; the production DeepSeek service still parses the response.
        var json = System.Text.Json.JsonSerializer.Serialize(new {
            choices = new[] { new { message = new { content = answer } } }
        });
        return new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }
    public DeepSeekService Service => new(new HttpClient(this) { BaseAddress = new Uri("https://ai.example.test/") },
        TestEnvironment.Config(("DeepSeek:ApiKey", "test-only")), NullLogger<DeepSeekService>.Instance);
}
