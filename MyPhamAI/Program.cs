using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.Services;

var boXayDung = WebApplication.CreateBuilder(args);

var chuoiKetNoi = boXayDung.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Chưa cấu hình ConnectionStrings:DefaultConnection. Hãy dùng User Secrets hoặc biến môi trường.");

boXayDung.Services.AddDbContext<ApplicationDbContext>(tuyChon =>
    tuyChon.UseSqlServer(chuoiKetNoi));

boXayDung.Services.AddScoped<IPasswordHasher<NguoiDung>, PasswordHasher<NguoiDung>>();
boXayDung.Services.AddScoped<ITaiKhoanService, TaiKhoanService>();
boXayDung.Services.AddScoped<IDanhMucQuanTriService, DanhMucQuanTriService>();
boXayDung.Services.AddScoped<IThuongHieuQuanTriService, ThuongHieuQuanTriService>();
boXayDung.Services.AddScoped<ISanPhamQuanTriService, SanPhamQuanTriService>();
boXayDung.Services.AddScoped<IThuocTinhSanPhamQuanTriService, ThuocTinhSanPhamQuanTriService>();
boXayDung.Services.AddScoped<IHinhAnhSanPhamQuanTriService, HinhAnhSanPhamQuanTriService>();
boXayDung.Services.AddScoped<INhaCungCapQuanTriService, NhaCungCapQuanTriService>();
boXayDung.Services.AddScoped<IKhoQuanTriService, KhoQuanTriService>();
boXayDung.Services.AddScoped<IPhieuNhapQuanTriService, PhieuNhapQuanTriService>();
boXayDung.Services.AddScoped<ITonKhoQuanTriService, TonKhoQuanTriService>();
boXayDung.Services.AddScoped<IPhieuXuatQuanTriService, PhieuXuatQuanTriService>();
boXayDung.Services.AddScoped<IPhieuKiemKeQuanTriService, PhieuKiemKeQuanTriService>();
boXayDung.Services.AddScoped<ILichSuTonKhoQuanTriService, LichSuTonKhoQuanTriService>();
boXayDung.Services.AddScoped<IQuetMaVachService, QuetMaVachService>();
boXayDung.Services.AddScoped<ISanPhamCongKhaiService, SanPhamCongKhaiService>();
boXayDung.Services.AddScoped<IGioHangService, GioHangService>();
boXayDung.Services.AddScoped<ISanPhamYeuThichService, SanPhamYeuThichService>();
boXayDung.Services.AddScoped<IDiaChiGiaoHangService, DiaChiGiaoHangService>();
boXayDung.Services.AddScoped<IDatHangService, DatHangService>();
boXayDung.Services.AddScoped<IDonHangQuanTriService, DonHangQuanTriService>();
boXayDung.Services.AddScoped<IDonHangCuaToiService, DonHangCuaToiService>();
boXayDung.Services.AddScoped<INguoiDungQuanTriService, NguoiDungQuanTriService>();
boXayDung.Services.AddScoped<IThuocTinhSanPhamQuanTriService, ThuocTinhSanPhamQuanTriService>();

boXayDung.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(tuyChon =>
    {
        tuyChon.LoginPath = "/tai-khoan/dang-nhap";
        tuyChon.AccessDeniedPath = "/tai-khoan/khong-co-quyen";
        tuyChon.Cookie.Name = "MyPhamAI.DangNhap";
        tuyChon.Cookie.HttpOnly = true;
        tuyChon.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        tuyChon.Cookie.SameSite = SameSiteMode.Lax;
        tuyChon.ExpireTimeSpan = TimeSpan.FromDays(7);
        tuyChon.SlidingExpiration = true;
    });

boXayDung.Services.AddAuthorization();
boXayDung.Services.AddControllersWithViews();

var ungDung = boXayDung.Build();

if (!ungDung.Environment.IsDevelopment())
{
    ungDung.UseExceptionHandler("/Home/Error");
    ungDung.UseHsts();
}

ungDung.UseHttpsRedirection();
ungDung.UseStaticFiles();
ungDung.UseRouting();
ungDung.UseAuthentication();
ungDung.UseAuthorization();

ungDung.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TrangChu}/{action=Index}/{id?}");

ungDung.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var phamVi = ungDung.Services.CreateScope())
{
    try
    {
        await KhoiTaoDuLieu.TaoTaiKhoanQuanTriAsync(phamVi.ServiceProvider);
    }
    catch (Exception ngoaiLe)
    {
        var ghiNhatKy = phamVi.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("KhoiTaoDuLieu");
        ghiNhatKy.LogError(ngoaiLe, "Không thể khởi tạo dữ liệu hệ thống.");
        throw;
    }
}

ungDung.Run();
