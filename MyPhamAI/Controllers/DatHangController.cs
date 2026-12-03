using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers;

[Authorize]
[Route("dat-hang")]
public class DatHangController : Controller
{
    private readonly IDatHangService _dichVu;
    private readonly IPayOSPaymentService _payOS;

    public DatHangController(IDatHangService dichVu, IPayOSPaymentService payOS)
    {
        _dichVu = dichVu;
        _payOS = payOS;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _dichVu.LayThongTinAsync(LayNguoiDungId());
        model.PayOSDaCauHinh = _payOS.DaCauHinh;
        if (model.ChiTiets.Count == 0)
        {
            TempData["Loi"] = "Giỏ hàng đang trống.";
            return RedirectToAction("Index", "GioHang");
        }

        return View(model);
    }

    [HttpPost("kiem-tra-ma-giam-gia")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KiemTraMaGiamGia(string? maGiamGia)
    {
        var ketQua = await _dichVu.KiemTraMaGiamGiaAsync(LayNguoiDungId(), maGiamGia);
        return Json(ketQua);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DatHangViewModel duLieu)
    {
        if (string.Equals(duLieu.PhuongThucThanhToan, "PAYOS", StringComparison.OrdinalIgnoreCase)
            && !_payOS.DaCauHinh)
        {
            ModelState.AddModelError(
                nameof(duLieu.PhuongThucThanhToan),
                "PayOS chưa được cấu hình. Vui lòng chọn COD hoặc liên hệ quản trị viên.");
        }

        if (!ModelState.IsValid)
        {
            var model = await _dichVu.LayThongTinAsync(LayNguoiDungId());
            model.PayOSDaCauHinh = _payOS.DaCauHinh;
            model.DiaChiGiaoHangId = duLieu.DiaChiGiaoHangId;
            model.PhuongThucThanhToan = duLieu.PhuongThucThanhToan;
            model.MaGiamGia = duLieu.MaGiamGia;
            model.GhiChu = duLieu.GhiChu;
            return View(model);
        }

        var ketQua = await _dichVu.TaoDonAsync(LayNguoiDungId(), duLieu);
        if (ketQua.Loi is not null)
        {
            TempData["Loi"] = ketQua.Loi;
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(duLieu.PhuongThucThanhToan, "PAYOS", StringComparison.OrdinalIgnoreCase))
        {
            var returnUrl = Url.Action(nameof(PayOSQuayLai), "DatHang", null, Request.Scheme)!;
            var cancelUrl = Url.Action(nameof(PayOSHuy), "DatHang", null, Request.Scheme)!;
            var lienKet = await _payOS.TaoLienKetThanhToanAsync(
                LayNguoiDungId(), ketQua.DonHangId!.Value, returnUrl, cancelUrl);

            if (lienKet.Loi is not null)
            {
                TempData["Loi"] = lienKet.Loi;
                return RedirectToAction(nameof(HoanTat), new { id = ketQua.DonHangId });
            }

            return Redirect(lienKet.DuongDanThanhToan!);
        }

        return RedirectToAction(nameof(HoanTat), new { id = ketQua.DonHangId });
    }

    [HttpGet("payos/quay-lai")]
    public async Task<IActionResult> PayOSQuayLai(long orderCode)
    {
        var donHangId = await _payOS.LayDonHangIdAsync(LayNguoiDungId(), orderCode);
        if (donHangId is null)
        {
            return NotFound();
        }

        TempData["ThongBao"] = "PayOS đã tiếp nhận giao dịch. Trạng thái thanh toán sẽ được cập nhật tự động.";
        return RedirectToAction(nameof(HoanTat), new { id = donHangId });
    }

    [HttpGet("payos/huy")]
    public async Task<IActionResult> PayOSHuy(long orderCode)
    {
        var donHangId = await _payOS.DanhDauDaHuyAsync(LayNguoiDungId(), orderCode);
        if (donHangId is null)
        {
            return NotFound();
        }

        TempData["Loi"] = "Bạn đã hủy hoặc chưa hoàn tất thanh toán PayOS. Đơn hàng vẫn được giữ để thanh toán lại.";
        return RedirectToAction(nameof(HoanTat), new { id = donHangId });
    }

    [HttpPost("payos/thanh-toan-lai/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThanhToanLaiPayOS(int id)
    {
        var returnUrl = Url.Action(nameof(PayOSQuayLai), "DatHang", null, Request.Scheme)!;
        var cancelUrl = Url.Action(nameof(PayOSHuy), "DatHang", null, Request.Scheme)!;
        var ketQua = await _payOS.TaoLienKetThanhToanAsync(
            LayNguoiDungId(), id, returnUrl, cancelUrl);
        if (ketQua.Loi is not null)
        {
            TempData["Loi"] = ketQua.Loi;
            return RedirectToAction(nameof(HoanTat), new { id });
        }

        return Redirect(ketQua.DuongDanThanhToan!);
    }

    [HttpGet("hoan-tat/{id:int}")]
    public async Task<IActionResult> HoanTat(int id)
    {
        var model = await _dichVu.LayHoanTatAsync(LayNguoiDungId(), id);
        return model is null ? NotFound() : View(model);
    }

    private int LayNguoiDungId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
