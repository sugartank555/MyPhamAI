using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers;

[Authorize]
[Route("tu-van-da")]
public class TuVanDaController : Controller
{
    private readonly ITuVanDaService _dichVu;

    public TuVanDaController(ITuVanDaService dichVu) => _dichVu = dichVu;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _dichVu.LayAsync(LayNguoiDungId()));

    [HttpPost("gui")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("deepseek")]
    public async Task<IActionResult> Gui(TuVanDaViewModel duLieu)
    {
        if (!ModelState.IsValid)
        {
            var model = await _dichVu.LayAsync(LayNguoiDungId());
            model.CauHoi = duLieu.CauHoi;
            model.LoaiDa = duLieu.LoaiDa;
            return View("Index", model);
        }

        return View("Index", await _dichVu.GuiAsync(
            LayNguoiDungId(), duLieu.CauHoi, duLieu.LoaiDa));
    }

    [HttpPost("gui-truc-tiep")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("deepseek")]
    public async Task<IActionResult> GuiTrucTiep(TuVanDaViewModel duLieu)
    {
        if (!ModelState.IsValid)
        {
            var loi = ModelState.Values
                .SelectMany(x => x.Errors)
                .Select(x => x.ErrorMessage)
                .FirstOrDefault();
            return BadRequest(new { loi = loi ?? "Nội dung tư vấn chưa hợp lệ." });
        }

        var ketQua = await _dichVu.GuiAsync(
            LayNguoiDungId(), duLieu.CauHoi, duLieu.LoaiDa);
        var traLoi = ketQua.TinNhans
            .LastOrDefault(x => x.VaiTro != "KhachHang")?.NoiDung;

        if (string.IsNullOrWhiteSpace(traLoi))
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { loi = "Trợ lý chưa tạo được câu trả lời. Hãy thử lại sau ít phút." });
        }

        return Json(new
        {
            traLoi,
            ketQua.DaDungTraLoiDuPhong,
            goiYSanPhams = ketQua.GoiYSanPhams.Select(x => new
            {
                x.TenSanPham,
                x.DuongDan,
                x.Gia,
                url = Url.Action("ChiTiet", "SanPham", new { duongDan = x.DuongDan })
            })
        });
    }

    [HttpGet("lich-su-truc-tiep")]
    public async Task<IActionResult> LichSuTrucTiep()
    {
        var ketQua = await _dichVu.LayAsync(LayNguoiDungId());
        return Json(new
        {
            ketQua.DeepSeekDaCauHinh,
            tinNhans = ketQua.TinNhans.TakeLast(20).Select(x => new
            {
                x.VaiTro,
                x.NoiDung,
                x.NgayTao,
                goiYSanPhams = x.GoiYSanPhams.Select(p => new
                {
                    p.TenSanPham,
                    p.DuongDan,
                    p.Gia,
                    url = Url.Action("ChiTiet", "SanPham", new { duongDan = p.DuongDan })
                })
            })
        });
    }

    private int LayNguoiDungId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
