using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles = "QuanTriVien")]
public class CongDungsController : Controller
{
    private readonly IThuocTinhSanPhamQuanTriService _dichVu; public CongDungsController(IThuocTinhSanPhamQuanTriService dichVu) => _dichVu = dichVu;
    public async Task<IActionResult> Index() => View(await _dichVu.LayCongDungsAsync()); public IActionResult Tao() => View("ChinhSua", new ThuocTinhSanPhamChinhSuaViewModel());
    public async Task<IActionResult> Sua(int id) { var item = await _dichVu.LayCongDungAsync(id); return item is null ? NotFound() : View("ChinhSua", new ThuocTinhSanPhamChinhSuaViewModel { Id = item.Id, Ten = item.TenCongDung, MoTa = item.MoTa }); }
    [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Tao(ThuocTinhSanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu); [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Sua(ThuocTinhSanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu);
    private async Task<IActionResult> LuuAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu) { if (ModelState.IsValid) { var loi = await _dichVu.LuuCongDungAsync(duLieu); if (loi is null) { TempData["ThongBao"] = "Đã lưu công dụng."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(string.Empty, loi); } return View("ChinhSua", duLieu); }
}
