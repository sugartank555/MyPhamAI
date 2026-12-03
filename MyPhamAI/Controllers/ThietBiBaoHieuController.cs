using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;

namespace MyPhamAI.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/iot/thiet-bi")]
public class ThietBiBaoHieuController : ControllerBase
{
    private readonly IThietBiBaoHieuService _thietBi;
    private readonly IConfiguration _cauHinh;

    public ThietBiBaoHieuController(
        IThietBiBaoHieuService thietBi,
        IConfiguration cauHinh)
    {
        _thietBi = thietBi;
        _cauHinh = cauHinh;
    }

    [HttpGet("trang-thai")]
    public IActionResult LayTrangThai([FromQuery] string maThietBi)
    {
        if (string.IsNullOrWhiteSpace(maThietBi) || maThietBi.Length > 64)
        {
            return BadRequest(new { loi = "Mã thiết bị không hợp lệ." });
        }

        var khoaCauHinh = _cauHinh["IoT:ApiKey"];
        if (string.IsNullOrWhiteSpace(khoaCauHinh))
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { loi = "Máy chủ chưa cấu hình IoT:ApiKey." });
        }

        var khoaGuiLen = Request.Headers["X-Device-Key"].ToString();
        if (!KhoaHopLe(khoaGuiLen, khoaCauHinh))
        {
            return Unauthorized(new { loi = "Khóa thiết bị không hợp lệ." });
        }

        var trangThai = _thietBi.GhiNhanKetNoi(maThietBi);
        return Ok(new
        {
            maThietBi,
            trangThai.Phien,
            trangThai.TrangThai,
            trangThai.MaVach,
            trangThai.ThoiDiem
        });
    }

    private static bool KhoaHopLe(string khoaGuiLen, string khoaCauHinh)
    {
        var a = Encoding.UTF8.GetBytes(khoaGuiLen);
        var b = Encoding.UTF8.GetBytes(khoaCauHinh);
        return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
    }
}
