using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DonHangCuaToiService : IDonHangCuaToiService
{
    private readonly ApplicationDbContext _duLieu;

    public DonHangCuaToiService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public Task<List<DonHangCuaToiViewModel>> LayAsync(int nguoiDungId) =>
        _duLieu.DonHangs
            .Where(x => x.NguoiDungId == nguoiDungId)
            .OrderByDescending(x => x.NgayTao)
            .Select(x => new DonHangCuaToiViewModel
            {
                Id = x.Id,
                MaDonHang = x.MaDonHang,
                NgayTao = x.NgayTao,
                TongTien = x.TongTien,
                PhuongThucThanhToan = x.PhuongThucThanhToan,
                TrangThaiDonHang = x.TrangThaiDonHang,
                TrangThaiThanhToan = x.TrangThaiThanhToan,
                MaGiaoDich = x.ThanhToans.OrderByDescending(t => t.Id)
                    .Select(t => t.MaGiaoDich).FirstOrDefault(),
                NgayThanhToan = x.ThanhToans.Where(t => t.NgayThanhToan != null)
                    .OrderByDescending(t => t.Id).Select(t => t.NgayThanhToan).FirstOrDefault(),
                TongSoLuong = x.ChiTietDonHangs.Sum(c => c.SoLuong)
            })
            .AsNoTracking()
            .ToListAsync();

    public Task<DonHangCuaToiChiTietViewModel?> LayChiTietAsync(
        int nguoiDungId,
        int donHangId) =>
        _duLieu.DonHangs
            .Where(x => x.Id == donHangId && x.NguoiDungId == nguoiDungId)
            .Select(x => new DonHangCuaToiChiTietViewModel
            {
                Id = x.Id,
                MaDonHang = x.MaDonHang,
                NgayTao = x.NgayTao,
                TongTien = x.TongTien,
                TamTinh = x.TamTinh,
                TienGiam = x.TienGiam,
                PhiVanChuyen = x.PhiVanChuyen,
                PhuongThucThanhToan = x.PhuongThucThanhToan,
                TrangThaiDonHang = x.TrangThaiDonHang,
                TrangThaiThanhToan = x.TrangThaiThanhToan,
                MaGiaoDich = x.ThanhToans.OrderByDescending(t => t.Id)
                    .Select(t => t.MaGiaoDich).FirstOrDefault(),
                NgayThanhToan = x.ThanhToans.Where(t => t.NgayThanhToan != null)
                    .OrderByDescending(t => t.Id).Select(t => t.NgayThanhToan).FirstOrDefault(),
                HoTenNguoiNhan = x.HoTenNguoiNhan,
                SoDienThoai = x.SoDienThoai,
                DiaChiGiaoHang = x.DiaChiGiaoHang,
                GhiChu = x.GhiChu,
                TongSoLuong = x.ChiTietDonHangs.Sum(c => c.SoLuong),
                ChiTiets = x.ChiTietDonHangs.Select(c => new ChiTietDonHangCuaToiViewModel
                {
                    TenSanPham = c.TenSanPham,
                    DuongDan = c.SanPham.DuongDan,
                    SoLuong = c.SoLuong,
                    DonGia = c.DonGia,
                    ThanhTien = c.ThanhTien
                }).ToList(),
                ThanhToans = x.ThanhToans.OrderByDescending(t => t.Id)
                    .Select(t => new ThanhToanDonHangViewModel
                    {
                        Id = t.Id,
                        NhaCungCap = t.NhaCungCap,
                        MaGiaoDich = t.MaGiaoDich,
                        SoTien = t.SoTien,
                        TrangThai = t.NhaCungCap == "COD"
                            && x.TrangThaiThanhToan == "DaThanhToan"
                                ? "DaThanhToan"
                                : t.TrangThai,
                        PhuongThuc = t.PhuongThuc,
                        NgayTao = t.NgayTao,
                        NgayThanhToan = t.NgayThanhToan
                    }).ToList()
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();

    public async Task<string?> HuyAsync(int nguoiDungId, int donHangId)
    {
        var donHang = await _duLieu.DonHangs
            .Include(x => x.ThanhToans)
            .FirstOrDefaultAsync(x => x.Id == donHangId && x.NguoiDungId == nguoiDungId);
        if (donHang is null) return "Không tìm thấy đơn hàng.";
        if (donHang.TrangThaiDonHang != "ChoXacNhan")
            return "Chỉ có thể huỷ đơn hàng đang chờ xác nhận.";

        donHang.TrangThaiDonHang = "DaHuy";
        donHang.NgayCapNhat = DateTime.UtcNow;
        if (donHang.TrangThaiThanhToan == "DaThanhToan")
        {
            donHang.TrangThaiThanhToan = "ChoHoanTien";
        }
        else
        {
            donHang.TrangThaiThanhToan = "DaHuy";
            foreach (var giaoDich in donHang.ThanhToans.Where(x => x.TrangThai == "ChoThanhToan"))
                giaoDich.TrangThai = "DaHuy";
        }

        await _duLieu.SaveChangesAsync();
        return null;
    }
}
