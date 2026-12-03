using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers;

[Route("tai-khoan")]
public class TaiKhoanController : Controller
{
    private readonly ITaiKhoanService _taiKhoanService;
    private readonly IPasswordHasher<NguoiDung> _maHoaMatKhau;

    public TaiKhoanController(
        ITaiKhoanService taiKhoanService,
        IPasswordHasher<NguoiDung> maHoaMatKhau)
    {
        _taiKhoanService = taiKhoanService;
        _maHoaMatKhau = maHoaMatKhau;
    }

    [HttpGet("dang-ky")]
    public IActionResult DangKy() => View(new DangKyViewModel());

    [HttpPost("dang-ky")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangKy(DangKyViewModel duLieu)
    {
        if (!ModelState.IsValid)
        {
            return View(duLieu);
        }

        var ketQua = await _taiKhoanService.DangKyAsync(duLieu);
        if (!ketQua.ThanhCong)
        {
            ModelState.AddModelError(string.Empty, ketQua.Loi!);
            return View(duLieu);
        }

        TempData["ThongBao"] = "Đăng ký thành công. Bạn hãy đăng nhập để tiếp tục.";
        return RedirectToAction(nameof(DangNhap));
    }

    [HttpGet("dang-nhap")]
    public IActionResult DangNhap(string? returnUrl)
    {
        ViewData["ReturnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View(new DangNhapViewModel());
    }

    [HttpPost("dang-nhap")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(DangNhapViewModel duLieu, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View(duLieu);
        }

        var nguoiDung = await _taiKhoanService.TimTheoTaiKhoanAsync(duLieu.TaiKhoan);
        if (nguoiDung is null || !nguoiDung.DangHoatDong ||
            _maHoaMatKhau.VerifyHashedPassword(nguoiDung, nguoiDung.MatKhauMaHoa, duLieu.MatKhau)
            == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập/email hoặc mật khẩu không đúng.");
            return View(duLieu);
        }

        var danhSachClaim = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, nguoiDung.Id.ToString()),
            new(ClaimTypes.Name, nguoiDung.TenDangNhap),
            new(ClaimTypes.Email, nguoiDung.Email),
            new(ClaimTypes.Role, nguoiDung.VaiTro)
        };

        var danhTinh = new ClaimsIdentity(danhSachClaim, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(danhTinh),
            new AuthenticationProperties { IsPersistent = duLieu.GhiNhoDangNhap });

        return Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet("ho-so")]
    public async Task<IActionResult> HoSo()
    {
        var hoSo = await _taiKhoanService.LayHoSoAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return hoSo is null ? NotFound() : View(hoSo);
    }

    [Authorize]
    [HttpPost("ho-so")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HoSo(HoSoCaNhanViewModel duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        var loi = await _taiKhoanService.CapNhatHoSoAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), duLieu);
        if (loi is not null) { ModelState.AddModelError(string.Empty, loi); return View(duLieu); }
        TempData["ThongBao"] = "Đã cập nhật hồ sơ cá nhân."; return RedirectToAction(nameof(HoSo));
    }

    [Authorize]
    [HttpGet("doi-mat-khau")]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

    [Authorize]
    [HttpPost("doi-mat-khau")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        var loi = await _taiKhoanService.DoiMatKhauAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), duLieu);
        if (loi is not null) { ModelState.AddModelError(string.Empty, loi); return View(duLieu); }
        TempData["ThongBao"] = "Đã đổi mật khẩu thành công."; return RedirectToAction(nameof(HoSo));
    }

    [Authorize]
    [HttpPost("dang-xuat")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet("khong-co-quyen")]
    public IActionResult KhongCoQuyen() => View();
}
