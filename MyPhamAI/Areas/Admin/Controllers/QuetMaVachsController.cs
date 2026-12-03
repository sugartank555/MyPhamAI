using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "NhanVien,QuanTriVien")]
public class QuetMaVachsController : Controller
{
    private readonly IQuetMaVachService _dichVu;
    private readonly IThietBiBaoHieuService _thietBi;
    private readonly string _maThietBiMacDinh;

    public QuetMaVachsController(
        IQuetMaVachService dichVu,
        IThietBiBaoHieuService thietBi,
        IConfiguration cauHinh)
    {
        _dichVu = dichVu;
        _thietBi = thietBi;
        _maThietBiMacDinh = cauHinh["IoT:DefaultDeviceId"] ?? "esp32-kho-01";
    }

    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult TrangThaiThietBi()
    {
        var trangThai = _thietBi.LayTrangThai(_maThietBiMacDinh);
        var dangKetNoi = trangThai.LanKetNoiCuoi.HasValue
            && DateTimeOffset.UtcNow - trangThai.LanKetNoiCuoi.Value <= TimeSpan.FromSeconds(8);

        return Ok(new
        {
            maThietBi = _maThietBiMacDinh,
            dangKetNoi,
            trangThai.LanKetNoiCuoi
        });
    }

    [HttpGet]
    public async Task<IActionResult> TimSanPham(string maVach)
    {
        if (string.IsNullOrWhiteSpace(maVach))
        {
            return BadRequest(new { loi = "Vui lòng nhập mã vạch." });
        }

        var ma = maVach.Trim();
        var ketQua = await _dichVu.TimSanPhamAsync(ma);
        if (ketQua is null)
        {
            return NotFound(new { loi = "Không tìm thấy sản phẩm có mã vạch này." });
        }

        return Ok(ketQua);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BaoHieu(string trangThai, string? maVach)
    {
        if (trangThai is not ("TimThay" or "KhongTimThay"))
        {
            return BadRequest(new { loi = "Trạng thái báo hiệu không hợp lệ." });
        }

        _thietBi.PhatTinHieu(_maThietBiMacDinh, trangThai, maVach?.Trim());
        return NoContent();
    }
}
