using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;using MyPhamAI.ViewModels;
namespace MyPhamAI.Controllers;
[Authorize][Route("dia-chi-giao-hang")]
public class DiaChiGiaoHangController:Controller
{
    private readonly IDiaChiGiaoHangService _dichVu;public DiaChiGiaoHangController(IDiaChiGiaoHangService dichVu)=>_dichVu=dichVu;
    [HttpGet("")]public async Task<IActionResult> Index()=>View(await _dichVu.LayAsync(LayNguoiDungId()));
    [HttpGet("them")]public IActionResult Tao()=>View("ChinhSua",new DiaChiGiaoHangChinhSuaViewModel());
    [HttpGet("sua/{id:int}")]public async Task<IActionResult> Sua(int id){var x=await _dichVu.LayTheoIdAsync(LayNguoiDungId(),id);return x is null?NotFound():View("ChinhSua",new DiaChiGiaoHangChinhSuaViewModel{Id=x.Id,HoTenNguoiNhan=x.HoTenNguoiNhan,SoDienThoai=x.SoDienThoai,TinhThanh=x.TinhThanh,QuanHuyen=x.QuanHuyen,PhuongXa=x.PhuongXa,DiaChiChiTiet=x.DiaChiChiTiet,LaDiaChiMacDinh=x.LaDiaChiMacDinh});}
    [HttpPost("them"),ValidateAntiForgeryToken]public Task<IActionResult> Tao(DiaChiGiaoHangChinhSuaViewModel d)=>LuuAsync(d);[HttpPost("sua"),ValidateAntiForgeryToken]public Task<IActionResult> Sua(DiaChiGiaoHangChinhSuaViewModel d)=>LuuAsync(d);[HttpPost("xoa"),ValidateAntiForgeryToken]public async Task<IActionResult> Xoa(int id){TempData["Loi"]=await _dichVu.XoaAsync(LayNguoiDungId(),id);return RedirectToAction(nameof(Index));}
    private async Task<IActionResult>LuuAsync(DiaChiGiaoHangChinhSuaViewModel d){if(ModelState.IsValid){var loi=await _dichVu.LuuAsync(LayNguoiDungId(),d);if(loi is null){TempData["ThongBao"]="Đã lưu địa chỉ giao hàng.";return RedirectToAction(nameof(Index));}ModelState.AddModelError(string.Empty,loi);}return View("ChinhSua",d);}private int LayNguoiDungId()=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
