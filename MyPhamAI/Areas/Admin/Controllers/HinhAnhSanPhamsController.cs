using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class HinhAnhSanPhamsController : Controller
{
    private readonly IHinhAnhSanPhamQuanTriService _hinhAnhService;
    public HinhAnhSanPhamsController(IHinhAnhSanPhamQuanTriService hinhAnhService) => _hinhAnhService = hinhAnhService;

    public async Task<IActionResult> Index(int sanPhamId)
    {
        var sanPham = await _hinhAnhService.LaySanPhamAsync(sanPhamId);
        if (sanPham is null) return NotFound();
        ViewBag.SanPham = sanPham;
        return View(await _hinhAnhService.LayDanhSachAsync(sanPhamId));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TaiLen(HinhAnhSanPhamTaiLenViewModel duLieu)
    {
        if (duLieu.TepAnhs.Count == 0) { TempData["Loi"] = "Vui lòng chọn ít nhất một ảnh."; return RedirectToAction(nameof(Index), new { duLieu.SanPhamId }); }
        TempData["Loi"] = await _hinhAnhService.TaiLenNhieuAsync(duLieu.SanPhamId, duLieu.TepAnhs);
        if (TempData["Loi"] is null) TempData["ThongBao"] = $"Đã tải lên {duLieu.TepAnhs.Count} ảnh.";
        return RedirectToAction(nameof(Index), new { duLieu.SanPhamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChonAnhChinh(int id, int sanPhamId)
    {
        TempData["Loi"] = await _hinhAnhService.ChonAnhChinhAsync(id);
        return RedirectToAction(nameof(Index), new { sanPhamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id, int sanPhamId)
    {
        TempData["Loi"] = await _hinhAnhService.XoaAsync(id);
        return RedirectToAction(nameof(Index), new { sanPhamId });
    }
}
