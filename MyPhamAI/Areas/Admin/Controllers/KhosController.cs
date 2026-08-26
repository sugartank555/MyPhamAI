using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles = "QuanTriVien")]
public class KhosController : Controller
{
    private readonly IKhoQuanTriService _dichVu; public KhosController(IKhoQuanTriService dichVu) => _dichVu = dichVu;
    public async Task<IActionResult> Index() => View(await _dichVu.LayDanhSachAsync()); public IActionResult Tao() => View("ChinhSua",new KhoChinhSuaViewModel());
    public async Task<IActionResult> Sua(int id) { var x=await _dichVu.LayTheoIdAsync(id); return x is null ? NotFound() : View("ChinhSua",new KhoChinhSuaViewModel{Id=x.Id,MaKho=x.MaKho,TenKho=x.TenKho,DiaChi=x.DiaChi,DangHoatDong=x.DangHoatDong}); }
    [HttpPost,ValidateAntiForgeryToken] public Task<IActionResult> Tao(KhoChinhSuaViewModel x)=>LuuAsync(x); [HttpPost,ValidateAntiForgeryToken] public Task<IActionResult> Sua(KhoChinhSuaViewModel x)=>LuuAsync(x);
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> DoiTrangThai(int id) { TempData["Loi"]=await _dichVu.DoiTrangThaiAsync(id); return RedirectToAction(nameof(Index)); }
    private async Task<IActionResult> LuuAsync(KhoChinhSuaViewModel x) { if(ModelState.IsValid){var loi=await _dichVu.LuuAsync(x);if(loi is null){TempData["ThongBao"]="Đã lưu kho.";return RedirectToAction(nameof(Index));}ModelState.AddModelError(string.Empty,loi);}return View("ChinhSua",x); }
}
