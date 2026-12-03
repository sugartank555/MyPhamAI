using System.Security.Claims; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Mvc.Rendering; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles="QuanTriVien,NhanVien")]
public class PhieuNhapsController:Controller
{
    private readonly IPhieuNhapQuanTriService _dichVu;public PhieuNhapsController(IPhieuNhapQuanTriService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index()=>View(await _dichVu.LayDanhSachAsync());
    public async Task<IActionResult> Tao(){await NapLuaChonAsync();return View(new PhieuNhapTaoViewModel());}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Tao(PhieuNhapTaoViewModel d){if(ModelState.IsValid&&int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var nguoiDungId)){var loi=await _dichVu.TaoAsync(d,nguoiDungId);if(loi is null){TempData["ThongBao"]="Đã xác nhận phiếu nhập và cập nhật tồn kho.";return RedirectToAction(nameof(Index));}ModelState.AddModelError(string.Empty,loi);}await NapLuaChonAsync();return View(d);}
    private async Task NapLuaChonAsync(){ViewBag.NhaCungCaps=new SelectList(await _dichVu.LayNhaCungCapsAsync(),"Id","TenNhaCungCap");ViewBag.Khos=new SelectList(await _dichVu.LayKhosAsync(),"Id","TenKho");ViewBag.SanPhams=new SelectList(await _dichVu.LaySanPhamsAsync(),"Id","TenSanPham");}
}
