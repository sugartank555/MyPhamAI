using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers;

[Route("san-pham")]
public class SanPhamController : Controller
{
    private readonly ISanPhamCongKhaiService _dichVu;
    private readonly IDeepSeekService _deepSeek;

    public SanPhamController(ISanPhamCongKhaiService dichVu, IDeepSeekService deepSeek)
    {
        _dichVu = dichVu;
        _deepSeek = deepSeek;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? danhMucId,
        int? thuongHieuId,
        int? loaiDaId,
        int? congDungId,
        decimal? giaTu,
        decimal? giaDen,
        string? sapXep,
        int trang = 1,
        string? cauHoiAI = null)
    {
        giaTu = giaTu is >= 0 ? giaTu : null;
        giaDen = giaDen is >= 0 ? giaDen : null;
        if (giaTu is not null && giaDen is not null && giaTu > giaDen)
        {
            (giaTu, giaDen) = (giaDen, giaTu);
        }

        return View(await _dichVu.LayDanhSachAsync(
            tuKhoa, danhMucId, thuongHieuId, loaiDaId, congDungId,
            giaTu, giaDen, sapXep, trang, cauHoiAI));
    }

    [HttpGet("tim-kiem-ai")]
    [EnableRateLimiting("deepseek")]
    public async Task<IActionResult> TimKiemAI(string? cauHoi)
    {
        if (string.IsNullOrWhiteSpace(cauHoi))
        {
            TempData["Loi"] = "Hãy mô tả sản phẩm bạn đang cần.";
            return RedirectToAction(nameof(Index));
        }

        cauHoi = cauHoi.Trim();
        if (cauHoi.Length > 500)
        {
            TempData["Loi"] = "Yêu cầu tìm kiếm không được dài quá 500 ký tự.";
            return RedirectToAction(nameof(Index));
        }

        var tuyChons = await _dichVu.LayDuLieuTimKiemAIAsync();
        var ketQua = await _deepSeek.PhanTichTimKiemSanPhamAsync(
            cauHoi, tuyChons, HttpContext.RequestAborted);

        if (ketQua is null)
        {
            ketQua = new KetQuaTimKiemAIViewModel { TuKhoa = cauHoi };
            TempData["ThongBao"] = "AI đang tạm bận, hệ thống đã tìm theo từ khóa của bạn.";
        }

        return RedirectToAction(nameof(Index), new
        {
            ketQua.TuKhoa,
            ketQua.DanhMucId,
            ketQua.ThuongHieuId,
            ketQua.LoaiDaId,
            ketQua.CongDungId,
            ketQua.GiaTu,
            ketQua.GiaDen,
            ketQua.SapXep,
            cauHoiAI = cauHoi
        });
    }

    [HttpGet("{duongDan}")]
    public async Task<IActionResult> ChiTiet(string duongDan)
    {
        var sanPham = await _dichVu.LayChiTietAsync(duongDan);
        return sanPham is null ? NotFound() : View(sanPham);
    }
}
