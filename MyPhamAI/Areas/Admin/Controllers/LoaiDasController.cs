using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles = "QuanTriVien")]
public class LoaiDasController : Controller
{
    private readonly IThuocTinhSanPhamQuanTriService _dichVu; public LoaiDasController(IThuocTinhSanPhamQuanTriService dichVu) => _dichVu = dichVu;
    public async Task<IActionResult> Index() => View(await _dichVu.LayLoaiDasAsync()); public IActionResult Tao() => View("ChinhSua", new ThuocTinhSanPhamChinhSuaViewModel());
    public async Task<IActionResult> Sua(int id) { var item = await _dichVu.LayLoaiDaAsync(id); return item is null ? NotFound() : View("ChinhSua", new ThuocTinhSanPhamChinhSuaViewModel { Id = item.Id, Ten = item.TenLoaiDa, MoTa = item.MoTa }); }
    [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Tao(ThuocTinhSanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu); [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Sua(ThuocTinhSanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu);
    private async Task<IActionResult> LuuAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu) { if (ModelState.IsValid) { var loi = await _dichVu.LuuLoaiDaAsync(duLieu); if (loi is null) { TempData["ThongBao"] = "Đã lưu loại da."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(string.Empty, loi); } return View("ChinhSua", duLieu); }
}
