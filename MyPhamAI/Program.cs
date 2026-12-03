using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.Services;
using MyPhamAI.Hubs;
using System.Security.Claims;
using System.Threading.RateLimiting;

var boXayDung = WebApplication.CreateBuilder(args);

var chuoiKetNoi = boXayDung.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Chưa cấu hình ConnectionStrings:DefaultConnection. Hãy dùng User Secrets hoặc biến môi trường.");

boXayDung.Services.AddScoped<ThongBaoQuanTriSaveChangesInterceptor>();
boXayDung.Services.AddDbContext<ApplicationDbContext>((nhaCungCap, tuyChon) =>
{
    tuyChon.UseSqlServer(
        chuoiKetNoi,
        sqlServer => sqlServer.EnableRetryOnFailure(
            maxRetryCount: 10,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null));
    tuyChon.AddInterceptors(nhaCungCap.GetRequiredService<ThongBaoQuanTriSaveChangesInterceptor>());
});

boXayDung.Services.AddScoped<IPasswordHasher<NguoiDung>, PasswordHasher<NguoiDung>>();
boXayDung.Services.AddScoped<ITaiKhoanService, TaiKhoanService>();
boXayDung.Services.AddScoped<IDanhMucQuanTriService, DanhMucQuanTriService>();
boXayDung.Services.AddScoped<IThuongHieuQuanTriService, ThuongHieuQuanTriService>();
boXayDung.Services.AddScoped<ISanPhamQuanTriService, SanPhamQuanTriService>();
boXayDung.Services.AddScoped<IThuocTinhSanPhamQuanTriService, ThuocTinhSanPhamQuanTriService>();
boXayDung.Services.AddScoped<ILiveChatService, LiveChatService>();
boXayDung.Services.AddScoped<ILiveChatImageStorage, LocalLiveChatImageStorage>();
boXayDung.Services.AddScoped<IThongBaoQuanTriService, ThongBaoQuanTriService>();
boXayDung.Services.AddScoped<IHinhAnhSanPhamQuanTriService, HinhAnhSanPhamQuanTriService>();
boXayDung.Services.AddScoped<INhaCungCapQuanTriService, NhaCungCapQuanTriService>();
boXayDung.Services.AddScoped<IKhoQuanTriService, KhoQuanTriService>();
boXayDung.Services.AddScoped<IPhieuNhapQuanTriService, PhieuNhapQuanTriService>();
boXayDung.Services.AddScoped<ITonKhoQuanTriService, TonKhoQuanTriService>();
boXayDung.Services.AddScoped<IPhieuXuatQuanTriService, PhieuXuatQuanTriService>();
boXayDung.Services.AddScoped<IPhieuKiemKeQuanTriService, PhieuKiemKeQuanTriService>();
boXayDung.Services.AddScoped<ILichSuTonKhoQuanTriService, LichSuTonKhoQuanTriService>();
boXayDung.Services.AddScoped<IDuBaoTonKhoService, DuBaoTonKhoService>();
boXayDung.Services.AddScoped<IQuetMaVachService, QuetMaVachService>();
boXayDung.Services.AddSingleton<IThietBiBaoHieuService, ThietBiBaoHieuService>();
boXayDung.Services.AddScoped<ISanPhamCongKhaiService, SanPhamCongKhaiService>();
boXayDung.Services.AddScoped<IGioHangService, GioHangService>();
boXayDung.Services.AddScoped<ISanPhamYeuThichService, SanPhamYeuThichService>();
boXayDung.Services.AddScoped<IDiaChiGiaoHangService, DiaChiGiaoHangService>();
boXayDung.Services.AddScoped<IDatHangService, DatHangService>();
boXayDung.Services.AddScoped<IPayOSPaymentService, PayOSPaymentService>();
boXayDung.Services.AddScoped<IDonHangQuanTriService, DonHangQuanTriService>();
boXayDung.Services.AddScoped<IDonHangCuaToiService, DonHangCuaToiService>();
boXayDung.Services.AddScoped<INguoiDungQuanTriService, NguoiDungQuanTriService>();
boXayDung.Services.AddScoped<IMaGiamGiaQuanTriService, MaGiamGiaQuanTriService>();
boXayDung.Services.AddScoped<IBannerService, BannerService>();
boXayDung.Services.AddScoped<IBaiVietService, BaiVietService>();
boXayDung.Services.AddScoped<ITuVanDaService, TuVanDaService>();
boXayDung.Services.AddHttpClient<IDeepSeekService, DeepSeekService>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://api.deepseek.com/");
    httpClient.Timeout = TimeSpan.FromSeconds(45);
});
boXayDung.Services.AddScoped<IDanhGiaService, DanhGiaService>();
boXayDung.Services.AddScoped<IDanhGiaQuanTriService, DanhGiaQuanTriService>();
boXayDung.Services.AddScoped<INhatKyHoatDongService, NhatKyHoatDongService>();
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
boXayDung.Services.AddRateLimiter(tuyChon =>
{
    tuyChon.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    tuyChon.AddPolicy("deepseek", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? httpContext.Connection.RemoteIpAddress?.ToString()
            ?? "an-danh",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    tuyChon.AddPolicy("live-chat-upload", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "an-danh",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
boXayDung.Services.AddControllersWithViews();
boXayDung.Services.AddSignalR();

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
ungDung.UseRateLimiter();
ungDung.UseAuthorization();

ungDung.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TrangChu}/{action=Index}/{id?}");

ungDung.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

ungDung.MapHub<LiveChatHub>("/hubs/live-chat");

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
