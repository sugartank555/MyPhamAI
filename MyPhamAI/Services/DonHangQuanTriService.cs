using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DonHangQuanTriService : IDonHangQuanTriService
{
    private readonly ApplicationDbContext _duLieu;
    private static readonly string[] TrangThaiHopLe =
        ["ChoXacNhan", "DaXacNhan", "DangGiao", "DaGiao", "DaHuy"];

    public DonHangQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public async Task<List<DonHangQuanTriViewModel>> LayDanhSachAsync(
        string? timKiem,
        string? trangThaiDonHang,
        string? phuongThucThanhToan = null,
        string? trangThaiThanhToan = null)
    {
        var truyVan = _duLieu.DonHangs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            truyVan = truyVan.Where(x => x.MaDonHang.Contains(timKiem)
                || x.HoTenNguoiNhan.Contains(timKiem)
                || x.SoDienThoai.Contains(timKiem));
        }
        if (!string.IsNullOrWhiteSpace(trangThaiDonHang))
        {
            truyVan = truyVan.Where(x => x.TrangThaiDonHang == trangThaiDonHang);
        }
        if (!string.IsNullOrWhiteSpace(phuongThucThanhToan))
        {
            truyVan = truyVan.Where(x => x.PhuongThucThanhToan == phuongThucThanhToan);
        }
        if (!string.IsNullOrWhiteSpace(trangThaiThanhToan))
        {
            truyVan = truyVan.Where(x => x.TrangThaiThanhToan == trangThaiThanhToan);
        }

        return await truyVan.OrderByDescending(x => x.NgayTao).Take(300)
            .Select(x => new DonHangQuanTriViewModel
            {
                Id = x.Id,
                MaDonHang = x.MaDonHang,
                KhachHang = x.HoTenNguoiNhan,
                SoDienThoai = x.SoDienThoai,
                TongTien = x.TongTien,
                PhuongThucThanhToan = x.PhuongThucThanhToan,
                TrangThaiDonHang = x.TrangThaiDonHang,
                TrangThaiThanhToan = x.TrangThaiThanhToan,
                MaGiaoDich = x.ThanhToans.OrderByDescending(t => t.Id)
                    .Select(t => t.MaGiaoDich).FirstOrDefault(),
                NgayThanhToan = x.ThanhToans.Where(t => t.NgayThanhToan != null)
                    .OrderByDescending(t => t.Id).Select(t => t.NgayThanhToan).FirstOrDefault(),
                TongSoLuong = x.ChiTietDonHangs.Sum(c => c.SoLuong),
                NgayTao = x.NgayTao,
                NgayCapNhat = x.NgayCapNhat
            }).ToListAsync();
    }

    public Task<DonHangQuanTriViewModel?> LayAsync(int id) =>
        _duLieu.DonHangs.Where(x => x.Id == id)
            .Select(x => new DonHangQuanTriViewModel
            {
                Id = x.Id,
                MaDonHang = x.MaDonHang,
                KhachHang = x.HoTenNguoiNhan,
                SoDienThoai = x.SoDienThoai,
                DiaChiGiaoHang = x.DiaChiGiaoHang,
                TamTinh = x.TamTinh,
                TienGiam = x.TienGiam,
                PhiVanChuyen = x.PhiVanChuyen,
                TongTien = x.TongTien,
                PhuongThucThanhToan = x.PhuongThucThanhToan,
                TrangThaiDonHang = x.TrangThaiDonHang,
                TrangThaiThanhToan = x.TrangThaiThanhToan,
                MaGiaoDich = x.ThanhToans.OrderByDescending(t => t.Id)
                    .Select(t => t.MaGiaoDich).FirstOrDefault(),
                NgayThanhToan = x.ThanhToans.Where(t => t.NgayThanhToan != null)
                    .OrderByDescending(t => t.Id).Select(t => t.NgayThanhToan).FirstOrDefault(),
                NgayTao = x.NgayTao,
                NgayCapNhat = x.NgayCapNhat,
                GhiChu = x.GhiChu,
                TongSoLuong = x.ChiTietDonHangs.Sum(c => c.SoLuong),
                ChiTiets = x.ChiTietDonHangs.Select(c => new ChiTietDonHangQuanTriViewModel
                {
                    TenSanPham = c.TenSanPham,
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
            }).AsNoTracking().FirstOrDefaultAsync();

    public async Task<string?> CapNhatTrangThaiAsync(int id, string trangThai)
    {
        if (!TrangThaiHopLe.Contains(trangThai)) return "Trạng thái đơn hàng không hợp lệ.";

        var donHang = await _duLieu.DonHangs.Include(x => x.ThanhToans)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (donHang is null) return "Không tìm thấy đơn hàng.";
        if (donHang.TrangThaiDonHang is "DaHuy" or "DaGiao")
            return "Đơn hàng đã kết thúc, không thể cập nhật.";

        var chuyenHopLe = donHang.TrangThaiDonHang switch
        {
            "ChoXacNhan" => trangThai is "DaXacNhan" or "DaHuy",
            "DaXacNhan" => trangThai is "DangGiao" or "DaHuy",
            "DangGiao" => trangThai == "DaGiao",
            _ => false
        };
        if (!chuyenHopLe) return "Không thể chuyển trạng thái đơn hàng theo hướng này.";

        var laPayOS = donHang.PhuongThucThanhToan == "PAYOS";
        if (trangThai is "DangGiao" or "DaGiao"
            && laPayOS && donHang.TrangThaiThanhToan != "DaThanhToan")
        {
            return "Đơn chuyển khoản PayOS chưa thanh toán, chưa thể chuyển sang giao hàng.";
        }

        donHang.TrangThaiDonHang = trangThai;
        donHang.NgayCapNhat = DateTime.UtcNow;

        if (trangThai == "DaGiao" && donHang.PhuongThucThanhToan == "COD")
        {
            donHang.TrangThaiThanhToan = "DaThanhToan";
            var giaoDichCod = donHang.ThanhToans.Where(x => x.NhaCungCap == "COD")
                .OrderByDescending(x => x.Id).FirstOrDefault();
            if (giaoDichCod is not null)
            {
                giaoDichCod.TrangThai = "DaThanhToan";
                giaoDichCod.NgayThanhToan = DateTime.UtcNow;
            }
        }
        else if (trangThai == "DaHuy")
        {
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
        }

        await _duLieu.SaveChangesAsync();
        return null;
    }
}
