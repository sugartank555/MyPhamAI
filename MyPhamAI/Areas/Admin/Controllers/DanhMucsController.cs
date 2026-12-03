using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class DanhMucsController : Controller
{
    private readonly IDanhMucQuanTriService _danhMucService;

    public DanhMucsController(IDanhMucQuanTriService danhMucService) => _danhMucService = danhMucService;

    public async Task<IActionResult> Index() => View(await _danhMucService.LayDanhSachAsync());

    [HttpGet]
    public IActionResult Tao() => View("ChinhSua", new DanhMucChinhSuaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(DanhMucChinhSuaViewModel duLieu) => await LuuAsync(duLieu);

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var danhMuc = await _danhMucService.LayTheoIdAsync(id);
        if (danhMuc is null) return NotFound();
        return View("ChinhSua", new DanhMucChinhSuaViewModel
        {
            Id = danhMuc.Id, TenDanhMuc = danhMuc.TenDanhMuc, DuongDan = danhMuc.DuongDan,
            MoTa = danhMuc.MoTa, HinhAnhHienTai = danhMuc.HinhAnh, HienThi = danhMuc.HienThi
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sua(DanhMucChinhSuaViewModel duLieu) => await LuuAsync(duLieu);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiHienThi(int id)
    {
        TempData["Loi"] = await _danhMucService.DoiTrangThaiHienThiAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        TempData["Loi"] = await _danhMucService.XoaMemAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> LuuAsync(DanhMucChinhSuaViewModel duLieu)
    {
        if (!ModelState.IsValid) return View("ChinhSua", duLieu);
        var loi = await _danhMucService.LuuAsync(duLieu);
        if (loi is not null) { ModelState.AddModelError(string.Empty, loi); return View("ChinhSua", duLieu); }
        TempData["ThongBao"] = duLieu.Id == 0 ? "Đã thêm danh mục." : "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Index));
    }
}
