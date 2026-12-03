using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyPhamAI.Interfaces;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien,NhanVien")]
public class DuBaoTonKhosController : Controller
{
    private readonly IDuBaoTonKhoService _duBao;
    private readonly IDeepSeekService _deepSeek;

    public DuBaoTonKhosController(IDuBaoTonKhoService duBao, IDeepSeekService deepSeek)
    {
        _duBao = duBao;
        _deepSeek = deepSeek;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int soNgayDuBao = 30)
    {
        var model = await _duBao.LayKetQuaGanNhatAsync(soNgayDuBao, HttpContext.RequestAborted);
        model.PhanTichAI = TempData["PhanTichAI"] as string;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Chay(int soNgayDuBao = 30)
    {
        var ketQua = await _duBao.ChayDuBaoAsync(soNgayDuBao, HttpContext.RequestAborted);
        TempData["ThongBao"] = $"Đã dự báo {ketQua.KetQuas.Count} sản phẩm cho {ketQua.SoNgayDuBao} ngày tới.";
        return RedirectToAction(nameof(Index), new { soNgayDuBao = ketQua.SoNgayDuBao });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("deepseek")]
    public async Task<IActionResult> PhanTichAI(int soNgayDuBao = 30)
    {
        var ketQua = await _duBao.LayKetQuaGanNhatAsync(soNgayDuBao, HttpContext.RequestAborted);
        if (!ketQua.KetQuas.Any())
        {
            TempData["Loi"] = "Hãy chạy dự báo trước khi yêu cầu DeepSeek phân tích.";
            return RedirectToAction(nameof(Index), new { soNgayDuBao = ketQua.SoNgayDuBao });
        }

        var phanTich = await _deepSeek.PhanTichDuBaoTonKhoAsync(
            ketQua.KetQuas, ketQua.SoNgayDuBao, HttpContext.RequestAborted);
        TempData["PhanTichAI"] = phanTich
            ?? "DeepSeek đang tạm bận nên chưa tạo được bản tóm tắt. Dữ liệu dự báo định lượng vẫn được giữ nguyên.";
        return RedirectToAction(nameof(Index), new { soNgayDuBao = ketQua.SoNgayDuBao });
    }
}
