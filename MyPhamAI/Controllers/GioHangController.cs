using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Controllers;
[Authorize][Route("gio-hang")]
public class GioHangController:Controller
{
    private readonly IGioHangService _dichVu;public GioHangController(IGioHangService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index()=>View(await _dichVu.LayAsync(LayNguoiDungId()));
    [HttpPost("them"),ValidateAntiForgeryToken]public async Task<IActionResult> Them(int sanPhamId,int soLuong=1,string? returnUrl=null){var loi=await _dichVu.ThemAsync(LayNguoiDungId(),sanPhamId,soLuong);if(loi is null)TempData["ThongBao"]="Đã thêm sản phẩm vào giỏ hàng.";else TempData["Loi"]=loi;return Url.IsLocalUrl(returnUrl)?LocalRedirect(returnUrl):RedirectToAction(nameof(Index));}
    [HttpPost("cap-nhat"),ValidateAntiForgeryToken]public async Task<IActionResult> CapNhat(int chiTietId,int soLuong){TempData["Loi"]=await _dichVu.CapNhatAsync(LayNguoiDungId(),chiTietId,soLuong);return RedirectToAction(nameof(Index));}
    [HttpPost("xoa"),ValidateAntiForgeryToken]public async Task<IActionResult> Xoa(int chiTietId){TempData["Loi"]=await _dichVu.XoaAsync(LayNguoiDungId(),chiTietId);return RedirectToAction(nameof(Index));}
    private int LayNguoiDungId()=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
