using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Controllers;
[Authorize][Route("san-pham-yeu-thich")]
public class SanPhamYeuThichController:Controller
{
    private readonly ISanPhamYeuThichService _dichVu;public SanPhamYeuThichController(ISanPhamYeuThichService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index()=>View(await _dichVu.LayAsync(LayNguoiDungId()));
    [HttpPost("them"),ValidateAntiForgeryToken]public async Task<IActionResult> Them(int sanPhamId,string? returnUrl=null){var loi=await _dichVu.ThemAsync(LayNguoiDungId(),sanPhamId);if(loi is null)TempData["ThongBao"]="Đã thêm vào danh sách yêu thích.";else TempData["Loi"]=loi;return Url.IsLocalUrl(returnUrl)?LocalRedirect(returnUrl):RedirectToAction(nameof(Index));}
    [HttpPost("xoa"),ValidateAntiForgeryToken]public async Task<IActionResult> Xoa(int sanPhamId){TempData["Loi"]=await _dichVu.XoaAsync(LayNguoiDungId(),sanPhamId);return RedirectToAction(nameof(Index));}
    private int LayNguoiDungId()=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
