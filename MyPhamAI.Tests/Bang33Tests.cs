using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MyPhamAI.Areas.Admin.Controllers;
using MyPhamAI.Controllers;
using MyPhamAI.Models;
using MyPhamAI.Services;
using MyPhamAI.ViewModels;
using PayOS.Crypto;
using PayOS.Models.Webhooks;
using Xunit;
using Xunit.Abstractions;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace MyPhamAI.Tests;

public class Bang33Tests(ITestOutputHelper output)
{
    private void Evidence(string text) => output.WriteLine("MINH CHUNG: " + text);

    [Fact(DisplayName = "KT01 | Dang nhap hop le - tao cookie xac thuc")]
    public async Task KT01_DangNhapHopLe()
    {
        using var env = new TestEnvironment();
        using var services = LoginServices();
        var controller = LoginController(env, services);
        var result = await controller.DangNhap(new DangNhapViewModel {
            TaiKhoan = "khach_test", MatKhau = TestEnvironment.Password }, null);
        Assert.IsType<RedirectToActionResult>(result);
        Assert.True(controller.ModelState.IsValid);
        Assert.Contains(".AspNetCore.Cookies=", controller.Response.Headers.SetCookie.ToString());
        var cookie = controller.Response.Headers.SetCookie.ToString().Split(';')[0].Split('=', 2)[1];
        var options = services.GetRequiredService<Microsoft.Extensions.Options.IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);
        var ticket = options.TicketDataFormat.Unprotect(cookie);
        Assert.NotNull(ticket);
        Assert.Equal("1", ticket.Principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.True(ticket.Principal.IsInRole("KhachHang"));
        var user = await new TaiKhoanService(env.Db, new PasswordHasher<NguoiDung>()).TimTheoTaiKhoanAsync("khach_test");
        Assert.Equal("KhachHang", user!.VaiTro);
        Evidence("Tai khoan du lieu test: dang nhap thanh cong; response co cookie xac thuc; vai tro KhachHang.");
    }

    [Fact(DisplayName = "KT02 | Sai mat khau - tu choi va khong tao cookie")]
    public async Task KT02_SaiMatKhau()
    {
        using var env = new TestEnvironment();
        using var services = LoginServices();
        var controller = LoginController(env, services);
        Assert.IsType<ViewResult>(await controller.DangNhap(new DangNhapViewModel {
            TaiKhoan = "khach_test", MatKhau = "WrongPassword!" }, null));
        Assert.False(controller.ModelState.IsValid);
        Assert.Equal(0, controller.Response.Headers.SetCookie.Count);
        Evidence("Sai mat khau: tra lai bieu mau, co loi ModelState, khong phat hanh cookie.");
    }

    [Fact(DisplayName = "KT03 | KhachHang bi middleware phan quyen chan trang quan tri")]
    public async Task KT03_PhanQuyen()
    {
        // Use the real controller's authorization metadata; simulate only the signed-in identity.
        var attributes = typeof(QuetMaVachsController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>().ToArray();
        Assert.NotEmpty(attributes);
        bool reached = false;
        using var server = new TestServer(new WebHostBuilder().ConfigureServices(s => {
            s.AddRouting(); s.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
            s.AddAuthorization();
        }).Configure(app => {
            app.UseRouting();
            app.Use(async (ctx, next) => {
                ctx.User = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.NameIdentifier, "1"), new Claim(ClaimTypes.Role, "KhachHang") }, "TestIdentity"));
                await next();
            });
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapGet("/admin-protected", async ctx => {
                reached = true; await ctx.Response.WriteAsync("protected");
            }).RequireAuthorization(attributes));
        }));
        var response = await server.CreateClient().GetAsync("/admin-protected");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("AccessDenied", response.Headers.Location!.ToString());
        Assert.False(reached);
        Evidence("Middleware that ap dung role cua controller Admin: KhachHang bi chuyen AccessDenied; endpoint khong chay. Danh tinh dang nhap duoc mo phong.");
    }

    [Fact(DisplayName = "KT04 | Gio hang - them 2, cap nhat 3, tong tien 300000")]
    public async Task KT04_GioHang()
    {
        using var env = new TestEnvironment();
        Assert.Null(await env.Cart.ThemAsync(1, 1, 2));
        var cart = await env.Cart.LayAsync(1);
        Assert.Equal(2, Assert.Single(cart.ChiTiets).SoLuong);
        Assert.Null(await env.Cart.CapNhatAsync(1, cart.ChiTiets[0].Id, 3));
        cart = await env.Cart.LayAsync(1);
        Assert.Equal(3, Assert.Single(cart.ChiTiets).SoLuong);
        Assert.Equal(300000m, cart.ChiTiets.Sum(x => x.ThanhTien));
        Evidence("Gia 100000; them 2, cap nhat 3; DB/gio hang co 1 dong, so luong 3, thanh tien 300000.");
    }

    [Fact(DisplayName = "KT05 | Dat hang - luu don, chi tiet, dia chi va tong tien")]
    public async Task KT05_DatHang()
    {
        using var env = new TestEnvironment();
        var id = await env.CreateOrder();
        env.Db.ChangeTracker.Clear();
        var order = await env.Db.DonHangs.Include(x => x.ChiTietDonHangs).Include(x => x.ThanhToans).SingleAsync(x => x.Id == id);
        var detail = Assert.Single(order.ChiTietDonHangs);
        Assert.Equal(1, order.NguoiDungId);
        Assert.Equal("Khách kiểm thử", order.HoTenNguoiNhan);
        Assert.Contains("01 Đường kiểm thử", order.DiaChiGiaoHang);
        Assert.Equal(2, detail.SoLuong);
        Assert.Equal(100000m, detail.DonGia);
        Assert.Equal(200000m, order.TongTien);
        Assert.Equal("ChoXacNhan", order.TrangThaiDonHang);
        Assert.Equal("COD", Assert.Single(order.ThanhToans).NhaCungCap);
        Assert.Empty(await env.Db.ChiTietGioHangs.ToListAsync());
        Evidence("Don COD: 2 x 100000 = 200000; dung dia chi/khach hang; co chi tiet va giao dich; gio hang duoc xoa.");
    }

    [Fact(DisplayName = "KT06 | Ma giam gia khong ton tai - khong giam tien")]
    public async Task KT06_MaGiamGia()
    {
        using var env = new TestEnvironment();
        Assert.Null(await env.Cart.ThemAsync(1, 1, 2));
        var result = await env.Orders.KiemTraMaGiamGiaAsync(1, "KHONG-TON-TAI");
        Assert.False(result.HopLe);
        Assert.NotEmpty(result.ThongBao);
        Assert.Equal(0m, result.TienGiam);
        Assert.Equal(200000m, result.TongTien);
        Evidence("Ma KHONG-TON-TAI bi tu choi; tien giam 0; tong tien giu nguyen 200000.");
    }

    [Fact(DisplayName = "KT07 | PayOS mo phong - xac minh chu ky, so tien va webhook lap")]
    public async Task KT07_PayOSWebhook()
    {
        using var env = new TestEnvironment();
        var id = await env.CreateOrder();
        var order = await env.Db.DonHangs.SingleAsync(x => x.Id == id);
        order.PhuongThucThanhToan = "PAYOS";
        var payment = await env.Db.ThanhToans.SingleAsync();
        payment.NhaCungCap = "PayOS"; payment.MaGiaoDich = "123456";
        await env.Db.SaveChangesAsync();
        const string key = "test-checksum-key-not-a-real-credential";
        var service = new PayOSPaymentService(env.Db, TestEnvironment.Config(
            ("PayOS:ClientId", "test-client"), ("PayOS:ApiKey", "test-api"), ("PayOS:ChecksumKey", key)),
            NullLogger<PayOSPaymentService>.Instance);
        var data = JsonSerializer.Deserialize<WebhookData>("""
            {"orderCode":123456,"amount":200000,"description":"TEST","accountNumber":"000000",
             "reference":"TEST-REFERENCE","transactionDateTime":"2026-01-01 10:00:00",
             "currency":"VND","paymentLinkId":"test-link","code":"00","desc":"success"}
            """)!;
        var webhook = new Webhook { Code = "00", Success = true, Data = data, Signature = "invalid" };
        Assert.False((await service.XuLyWebhookAsync(webhook)).HopLe);
        Assert.Equal("ChoThanhToan", (await env.Db.ThanhToans.SingleAsync()).TrangThai);
        data.Amount = 199999;
        webhook.Signature = new CryptoProvider().CreateSignatureFromObject(data, key)!;
        Assert.False((await service.XuLyWebhookAsync(webhook)).HopLe);
        Assert.Equal("ChoThanhToan", (await env.Db.ThanhToans.SingleAsync()).TrangThai);
        data.Amount = 200000;
        webhook.Signature = new CryptoProvider().CreateSignatureFromObject(data, key)!;
        Assert.True((await service.XuLyWebhookAsync(webhook)).HopLe);
        var time = payment.NgayThanhToan;
        Assert.NotNull(time);
        Assert.True((await service.XuLyWebhookAsync(webhook)).HopLe);
        env.Db.ChangeTracker.Clear();
        payment = await env.Db.ThanhToans.SingleAsync();
        Assert.Equal("DaThanhToan", payment.TrangThai);
        Assert.Equal(time, payment.NgayThanhToan);
        Assert.Equal("DaThanhToan", (await env.Db.DonHangs.SingleAsync()).TrangThaiThanhToan);
        Assert.Equal(1, await env.Db.ThanhToans.CountAsync());
        Evidence("Webhook tao cuc bo: chu ky sai bi tu choi; chu ky dung + 200000 cap nhat thanh toan; gui lap khong tao giao dich moi. Khong chuyen tien that.");
    }

    [Fact(DisplayName = "KT08 | Nhap kho - ton 10 thanh 15, co phieu va lich su")]
    public async Task KT08_NhapKho()
    {
        using var env = new TestEnvironment();
        Assert.Null(await env.Imports.TaoAsync(new PhieuNhapTaoViewModel {
            NhaCungCapId = 1, KhoId = 1, SanPhamId = 1, SoLo = "LO01",
            HanSuDung = DateTime.Today.AddYears(1), SoLuong = 5, DonGiaNhap = 60000 }, 2));
        Assert.Equal(15, env.Stock());
        Assert.Equal("DaXacNhan", (await env.Db.PhieuNhaps.SingleAsync()).TrangThai);
        Assert.Equal(5, (await env.Db.ChiTietPhieuNhaps.SingleAsync()).SoLuong);
        var history = await env.Db.LichSuTonKhos.SingleAsync();
        Assert.Equal(10, history.SoLuongTruoc); Assert.Equal(5, history.SoLuongThayDoi); Assert.Equal(15, history.SoLuongSau);
        Evidence("Ton truoc 10; nhap 5; ton sau 15; 1 phieu DaXacNhan, 1 chi tiet va 1 lich su +5.");
    }

    [Fact(DisplayName = "KT09 | Xuat 11 khi ton 10 - tu choi, khong doi du lieu")]
    public async Task KT09_XuatVuotTon()
    {
        using var env = new TestEnvironment();
        var error = await env.Exports.TaoAsync(new PhieuXuatTaoViewModel { KhoId = 1, SanPhamId = 1, SoLuong = 11 }, 2);
        Assert.NotNull(error);
        Assert.Contains("không đủ", error);
        Assert.Equal(10, env.Stock());
        Assert.Equal(0, await env.Db.PhieuXuats.CountAsync());
        Assert.Equal(0, await env.Db.LichSuTonKhos.CountAsync());
        Evidence("Yeu cau xuat 11 > ton 10: bi tu choi; ton van 10; khong tao phieu/lich su.");
    }

    [Fact(DisplayName = "KT10 | Xac nhan xuat cung don 2 lan - chi tru ton mot lan")]
    public async Task KT10_XuatDonLap()
    {
        using var env = new TestEnvironment();
        var id = await env.CreateOrder();
        var order = await env.Db.DonHangs.SingleAsync(x => x.Id == id);
        order.TrangThaiDonHang = "DaXacNhan"; await env.Db.SaveChangesAsync();
        var request = new XuatKhoDonHangXacNhanViewModel { DonHangId = id, KhoId = 1,
            ChiTiets = [new XuatKhoDonHangChiTietViewModel { SanPhamId = 1, SoLuongCanXuat = 2 }] };
        Assert.Null(await env.Exports.XacNhanXuatDonHangAsync(request, 2));
        Assert.Equal(8, env.Stock());
        Assert.NotNull(await env.Exports.XacNhanXuatDonHangAsync(request, 2));
        Assert.Equal(8, env.Stock());
        Assert.Equal(1, await env.Db.PhieuXuats.CountAsync());
        Assert.Equal(1, await env.Db.LichSuTonKhos.CountAsync());
        Evidence("Cung DonHangId: lan 1 xuat 2 (10 -> 8); lan 2 bi tu choi; van 8, chi 1 phieu/lich su. Pham vi: xuat theo don, gui lap tuan tu.");
    }

    [Fact(DisplayName = "KT11 | AI HTTP mo phong - phan tich dieu kien va loc san pham that")]
    public async Task KT11_TimKiemAI()
    {
        using var env = new TestEnvironment();
        env.Db.SanPhams.AddRange(
            new SanPham { MaSanPham = "SP02", TenSanPham = "Kem đắt", DuongDan = "kem-dat", GiaBan = 200000, DanhMucId = 1, ThuongHieuId = 1 },
            new SanPham { MaSanPham = "SP03", TenSanPham = "Serum", DuongDan = "serum", GiaBan = 100000, DanhMucId = 1, ThuongHieuId = 1 },
            new SanPham { MaSanPham = "SP04", TenSanPham = "Kem đã xóa", DuongDan = "kem-xoa", GiaBan = 100000, DanhMucId = 1, ThuongHieuId = 1, DaXoa = true });
        await env.Db.SaveChangesAsync();
        using var http = new AiHttpHandler(HttpStatusCode.OK,
            "{\"tuKhoa\":\"Kem\",\"giaTu\":50000,\"giaDen\":150000}");
        var catalog = new SanPhamCongKhaiService(env.Db);
        var controller = new SanPhamController(catalog, http.Service);
        TestEnvironment.Prepare(controller);
        var redirect = Assert.IsType<RedirectToActionResult>(await controller.TimKiemAI("Kem từ 50 đến 150 nghìn"));
        Assert.Equal("Kem", redirect.RouteValues!["TuKhoa"]);
        var min = (decimal?)redirect.RouteValues["GiaTu"];
        var max = (decimal?)redirect.RouteValues["GiaDen"];
        Assert.Equal(50000m, min); Assert.Equal(150000m, max);
        var results = await catalog.LayDanhSachAsync("Kem", null, null, null, null, min, max, null, 1);
        Assert.Equal(1, Assert.Single(results.SanPhams).Id);
        Assert.All(results.SanPhams, p => Assert.InRange(p.GiaKhuyenMai ?? p.GiaBan, 50000m, 150000m));
        Evidence("DeepSeek HTTP gia lap tra bo loc Kem/50000..150000; controller va truy van that tra SP01 gia 100000. Khong danh gia chat luong mo hinh AI that.");
    }

    [Fact(DisplayName = "KT12 | AI mo phong - truyen yeu cau hoi bo sung, luu va tra phan hoi")]
    public async Task KT12_ThieuThongTinAI()
    {
        using var env = new TestEnvironment();
        using var http = new AiHttpHandler(HttpStatusCode.OK, "Bạn thuộc loại da nào và ngân sách dự kiến bao nhiêu?");
        var result = await new TuVanDaService(env.Db, http.Service).GuiAsync(1, "Tôi muốn mua mỹ phẩm", null);
        using var body = JsonDocument.Parse(http.RequestBody!);
        var prompt = body.RootElement.GetProperty("messages")[0].GetProperty("content").GetString()!;
        Assert.Contains("Nếu thông tin chưa đủ", prompt);
        Assert.Contains("loại da nào", result.TinNhans.Last().NoiDung);
        Assert.False(result.DaDungTraLoiDuPhong);
        Assert.Equal(2, await env.Db.TinNhans.CountAsync());
        Assert.Equal(10, env.Stock());
        Evidence("Kiem tra prompt co yeu cau hoi bo sung va app luu/tra cau hoi gia lap; 2 tin nhan, ton khong doi. Chua chung minh AI that tu hoi dung.");
    }

    [Fact(DisplayName = "KT13 | AI HTTP 503 - phan hoi du phong, tra cuu va gio hang van dung")]
    public async Task KT13_AIKhongKhaDung()
    {
        using var env = new TestEnvironment();
        using var http = new AiHttpHandler(HttpStatusCode.ServiceUnavailable, "");
        var result = await new TuVanDaService(env.Db, http.Service).GuiAsync(1, "Tư vấn dưỡng ẩm", null);
        Assert.True(result.DaDungTraLoiDuPhong);
        Assert.NotEmpty(result.TinNhans.Last().NoiDung);
        Assert.Null(await env.Cart.ThemAsync(1, 1, 1));
        Assert.Single((await env.Cart.LayAsync(1)).ChiTiets);
        Assert.NotNull(await new QuetMaVachService(env.Db).TimSanPhamAsync("8930000000001"));
        Evidence("Gia lap DeepSeek HTTP 503: bat co DaDungTraLoiDuPhong, co tra loi du phong; tra cuu va them gio hang van thanh cong. Chua kiem tra thong bao giao dien.");
    }

    [Fact(DisplayName = "KT14 | Ma vach hop le - dung san pham va trang thai TimThay")]
    public async Task KT14_MaHopLe()
    {
        using var env = new TestEnvironment();
        var device = new ThietBiBaoHieuService();
        var controller = Scanner(env, device);
        var product = Assert.IsType<KetQuaQuetMaVachViewModel>(
            Assert.IsType<OkObjectResult>(await controller.TimSanPham("8930000000001")).Value);
        Assert.Equal(1, product.Id);
        Assert.IsType<NoContentResult>(controller.BaoHieu("TimThay", product.MaVach));
        Assert.Equal("TimThay", device.LayTrangThai("esp32-test").TrangThai);
        Assert.Equal(10, env.Stock());
        Evidence("Ma 8930000000001 -> SP01; API bao hieu luu TimThay; ton van 10. Chi kiem tra server, chua quet camera/quan sat LED xanh.");
    }

    [Fact(DisplayName = "KT15 | Ma vach khong ton tai - 404 va KhongTimThay, ton khong doi")]
    public async Task KT15_MaKhongTonTai()
    {
        using var env = new TestEnvironment();
        var device = new ThietBiBaoHieuService();
        var controller = Scanner(env, device);
        Assert.IsType<NotFoundObjectResult>(await controller.TimSanPham("KHONG-TON-TAI"));
        Assert.IsType<NoContentResult>(controller.BaoHieu("KhongTimThay", "KHONG-TON-TAI"));
        Assert.Equal("KhongTimThay", device.LayTrangThai("esp32-test").TrangThai);
        Assert.Equal(10, env.Stock());
        Assert.Equal(0, await env.Db.LichSuTonKhos.CountAsync());
        Evidence("Ma khong ton tai -> HTTP 404; trang thai server KhongTimThay; ton 10, khong co bien dong. Chua quan sat LED do.");
    }

    [Fact(DisplayName = "KT16 | Khong co ESP32 polling - tra cuu van thanh cong va ton khong doi")]
    public async Task KT16_ThietBiOffline()
    {
        using var env = new TestEnvironment();
        var device = new ThietBiBaoHieuService();
        var controller = Scanner(env, device);
        Assert.Null(device.LayTrangThai("esp32-test").LanKetNoiCuoi);
        Assert.IsType<OkObjectResult>(await controller.TimSanPham("8930000000001"));
        Assert.IsType<NoContentResult>(controller.BaoHieu("TimThay", "8930000000001"));
        var status = JsonSerializer.Serialize(Assert.IsType<OkObjectResult>(controller.TrangThaiThietBi()).Value);
        using var parsed = JsonDocument.Parse(status);
        Assert.False(parsed.RootElement.GetProperty("dangKetNoi").GetBoolean());
        Assert.Equal(10, env.Stock());
        Assert.Equal(0, await env.Db.LichSuTonKhos.CountAsync());
        Evidence("Khong co ket noi/poll ESP32: dangKetNoi=false; API van tra san pham, nhan trang thai; ton van 10. Mo phong offline phia server.");
    }

    private static QuetMaVachsController Scanner(TestEnvironment env, ThietBiBaoHieuService device) =>
        new(new QuetMaVachService(env.Db), device, TestEnvironment.Config(("IoT:DefaultDeviceId", "esp32-test")));
    private static ServiceProvider LoginServices()
    {
        var services = new ServiceCollection();
        services.AddLogging(); services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        return services.BuildServiceProvider();
    }
    private static TaiKhoanController LoginController(TestEnvironment env, IServiceProvider services)
    {
        var hasher = new PasswordHasher<NguoiDung>();
        var controller = new TaiKhoanController(new TaiKhoanService(env.Db, hasher), hasher);
        TestEnvironment.Prepare(controller, services);
        return controller;
    }
}
