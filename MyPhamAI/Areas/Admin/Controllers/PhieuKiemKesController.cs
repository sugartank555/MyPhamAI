using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.AspNetCore.Mvc.Rendering;using MyPhamAI.Interfaces;using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles="QuanTriVien,NhanVien")]
public class PhieuKiemKesController:Controller
{
    private readonly IPhieuKiemKeQuanTriService _dichVu;public PhieuKiemKesController(IPhieuKiemKeQuanTriService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index()=>View(await _dichVu.LayDanhSachAsync());
    public async Task<IActionResult> Tao(){await NapLuaChonAsync();return View(new PhieuKiemKeTaoViewModel());}
    [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Tao(PhieuKiemKeTaoViewModel d){if(ModelState.IsValid&&int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var nguoiDungId)){var loi=await _dichVu.TaoAsync(d,nguoiDungId);if(loi is null){TempData["ThongBao"]="Đã xác nhận kiểm kê và điều chỉnh tồn kho.";return RedirectToAction(nameof(Index));}ModelState.AddModelError(string.Empty,loi);}await NapLuaChonAsync();return View(d);}
    private async Task NapLuaChonAsync()=>ViewBag.TonKhos=new SelectList(await _dichVu.LayLuaChonTonKhoAsync(),"Id","HienThi");
}
