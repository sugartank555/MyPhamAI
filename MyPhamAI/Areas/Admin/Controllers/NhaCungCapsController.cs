using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles = "QuanTriVien")]
public class NhaCungCapsController : Controller
{
    private readonly INhaCungCapQuanTriService _dichVu; public NhaCungCapsController(INhaCungCapQuanTriService dichVu) => _dichVu = dichVu;
    public async Task<IActionResult> Index() => View(await _dichVu.LayDanhSachAsync()); public IActionResult Tao() => View("ChinhSua", new NhaCungCapChinhSuaViewModel());
    public async Task<IActionResult> Sua(int id) { var x = await _dichVu.LayTheoIdAsync(id); return x is null ? NotFound() : View("ChinhSua", new NhaCungCapChinhSuaViewModel { Id=x.Id, MaNhaCungCap=x.MaNhaCungCap, TenNhaCungCap=x.TenNhaCungCap, NguoiLienHe=x.NguoiLienHe, SoDienThoai=x.SoDienThoai, Email=x.Email, DiaChi=x.DiaChi, DangHoatDong=x.DangHoatDong }); }
    [HttpPost,ValidateAntiForgeryToken] public Task<IActionResult> Tao(NhaCungCapChinhSuaViewModel x) => LuuAsync(x); [HttpPost,ValidateAntiForgeryToken] public Task<IActionResult> Sua(NhaCungCapChinhSuaViewModel x) => LuuAsync(x);
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> DoiTrangThai(int id) { TempData["Loi"] = await _dichVu.DoiTrangThaiAsync(id); return RedirectToAction(nameof(Index)); }
    private async Task<IActionResult> LuuAsync(NhaCungCapChinhSuaViewModel x) { if (ModelState.IsValid) { var loi=await _dichVu.LuuAsync(x); if(loi is null) { TempData["ThongBao"]="Đã lưu nhà cung cấp."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(string.Empty,loi); } return View("ChinhSua",x); }
}
