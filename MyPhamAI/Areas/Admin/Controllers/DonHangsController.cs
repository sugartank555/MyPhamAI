using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Helpers;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien,NhanVien")]
public class DonHangsController : Controller
{
    private readonly IDonHangQuanTriService _dichVu;
    private readonly IPhieuXuatQuanTriService _xuatKho;
    private readonly INhatKyHoatDongService _nhatKy;

    public DonHangsController(
        IDonHangQuanTriService dichVu,
        IPhieuXuatQuanTriService xuatKho,
        INhatKyHoatDongService nhatKy)
    {
        _dichVu = dichVu;
        _xuatKho = xuatKho;
        _nhatKy = nhatKy;
    }

    public async Task<IActionResult> Index(
        string? timKiem,
        string? trangThai,
        string? phuongThucThanhToan,
        string? trangThaiThanhToan)
    {
        ViewBag.TimKiem = timKiem;
        ViewBag.TrangThai = trangThai;
        ViewBag.PhuongThucThanhToan = phuongThucThanhToan;
        ViewBag.TrangThaiThanhToan = trangThaiThanhToan;
        return View(await _dichVu.LayDanhSachAsync(
            timKiem, trangThai, phuongThucThanhToan, trangThaiThanhToan));
    }

    [HttpGet]
    public async Task<IActionResult> TaiCsv(
        string? timKiem,
        string? trangThai,
        string? phuongThucThanhToan,
        string? trangThaiThanhToan)
    {
        var danhSach = await _dichVu.LayDanhSachAsync(
            timKiem, trangThai, phuongThucThanhToan, trangThaiThanhToan);
        var noiDung = new StringBuilder(
            "Mã đơn,Khách hàng,Số điện thoại,Tổng tiền,Phương thức thanh toán,Trạng thái thanh toán,Mã giao dịch,Trạng thái đơn,Ngày tạo,Ngày thanh toán\r\n");
        foreach (var donHang in danhSach)
        {
            noiDung.AppendLine(string.Join(',',
                Csv(donHang.MaDonHang),
                Csv(donHang.KhachHang),
                Csv(donHang.SoDienThoai),
                donHang.TongTien,
                Csv(TrangThaiHienThi.TenPhuongThuc(donHang.PhuongThucThanhToan)),
                Csv(TrangThaiHienThi.TenThanhToan(
                    donHang.TrangThaiThanhToan, donHang.PhuongThucThanhToan)),
                Csv(donHang.MaGiaoDich),
                Csv(TrangThaiHienThi.TenDonHang(donHang.TrangThaiDonHang)),
                donHang.NgayTao.ToString("yyyy-MM-dd HH:mm"),
                donHang.NgayThanhToan?.ToString("yyyy-MM-dd HH:mm") ?? string.Empty));
        }
        return File(new UTF8Encoding(true).GetBytes(noiDung.ToString()),
            "text/csv; charset=utf-8", $"don-hang-{DateTime.Now:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var model = await _dichVu.LayAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpGet]
    public async Task<IActionResult> XuatKho(int id)
    {
        var model = await _xuatKho.LayDonDeXuatKhoAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpGet]
    public async Task<IActionResult> KiemTraMaVachXuatKho(int id, string maVach)
    {
        var ketQua = await _xuatKho.KiemTraMaVachDonHangAsync(id, maVach);
        return ketQua.Loi is null ? Json(ketQua.SanPham) : BadRequest(new { loi = ketQua.Loi });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhanXuatKho(XuatKhoDonHangXacNhanViewModel duLieu)
    {
        var nguoiDungId = LayNguoiDungId();
        var loi = await _xuatKho.XacNhanXuatDonHangAsync(duLieu, nguoiDungId);
        if (loi is not null)
        {
            TempData["Loi"] = loi;
            return RedirectToAction(nameof(XuatKho), new { id = duLieu.DonHangId });
        }

        var donHang = await _dichVu.LayAsync(duLieu.DonHangId);
        await _nhatKy.GhiAsync(nguoiDungId, "Xuất kho đơn hàng", "Đơn hàng",
            donHang?.MaDonHang, "Đã quét đủ hàng, tạo phiếu xuất và chuyển sang Đang giao.");
        TempData["ThongBao"] = "Đã xác nhận xuất kho, trừ tồn và chuyển đơn sang Đang giao.";
        return RedirectToAction(nameof(ChiTiet), new { id = duLieu.DonHangId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai)
    {
        var loi = await _dichVu.CapNhatTrangThaiAsync(id, trangThai);
        if (loi is null)
        {
            var donHang = await _dichVu.LayAsync(id);
            await _nhatKy.GhiAsync(LayNguoiDungId(), "Cập nhật đơn hàng", "Đơn hàng",
                donHang?.MaDonHang, $"Chuyển trạng thái sang {trangThai}.");
            TempData["ThongBao"] = "Đã cập nhật trạng thái đơn hàng.";
        }
        else
        {
            TempData["Loi"] = loi;
        }
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private int LayNguoiDungId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static string Csv(string? giaTri) =>
        $"\"{(giaTri ?? string.Empty).Replace("\"", "\"\"")}\"";
}
