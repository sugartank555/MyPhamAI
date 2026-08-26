using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class ThuongHieusController : Controller
{
    private readonly IThuongHieuQuanTriService _thuongHieuService;

    public ThuongHieusController(IThuongHieuQuanTriService thuongHieuService) => _thuongHieuService = thuongHieuService;

    public async Task<IActionResult> Index() => View(await _thuongHieuService.LayDanhSachAsync());

    [HttpGet]
    public IActionResult Tao() => View("ChinhSua", new ThuongHieuChinhSuaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(ThuongHieuChinhSuaViewModel duLieu) => await LuuAsync(duLieu);

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var thuongHieu = await _thuongHieuService.LayTheoIdAsync(id);
        if (thuongHieu is null) return NotFound();
        return View("ChinhSua", new ThuongHieuChinhSuaViewModel
        {
            Id = thuongHieu.Id, TenThuongHieu = thuongHieu.TenThuongHieu, DuongDan = thuongHieu.DuongDan,
            Logo = thuongHieu.Logo, MoTa = thuongHieu.MoTa, QuocGia = thuongHieu.QuocGia, HienThi = thuongHieu.HienThi
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sua(ThuongHieuChinhSuaViewModel duLieu) => await LuuAsync(duLieu);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiHienThi(int id)
    {
        TempData["Loi"] = await _thuongHieuService.DoiTrangThaiHienThiAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        TempData["Loi"] = await _thuongHieuService.XoaMemAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> LuuAsync(ThuongHieuChinhSuaViewModel duLieu)
    {
        if (!ModelState.IsValid) return View("ChinhSua", duLieu);
        var loi = await _thuongHieuService.LuuAsync(duLieu);
        if (loi is not null) { ModelState.AddModelError(string.Empty, loi); return View("ChinhSua", duLieu); }
        TempData["ThongBao"] = duLieu.Id == 0 ? "Đã thêm thương hiệu." : "Đã cập nhật thương hiệu.";
        return RedirectToAction(nameof(Index));
    }
}
