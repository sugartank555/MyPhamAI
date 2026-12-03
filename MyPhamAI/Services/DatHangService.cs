using System.Data;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DatHangService : IDatHangService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly ILogger<DatHangService> _ghiNhatKy;

    public DatHangService(
        ApplicationDbContext duLieu,
        ILogger<DatHangService> ghiNhatKy)
    {
        _duLieu = duLieu;
        _ghiNhatKy = ghiNhatKy;
    }

    public async Task<DatHangViewModel> LayThongTinAsync(int nguoiDungId)
    {
        var diaChis = await _duLieu.DiaChiGiaoHangs
            .Where(x => x.NguoiDungId == nguoiDungId)
            .OrderByDescending(x => x.LaDiaChiMacDinh)
            .AsNoTracking()
            .ToListAsync();

        var gioHang = await _duLieu.GioHangs
            .Include(x => x.ChiTietGioHangs)
            .ThenInclude(x => x.SanPham)
            .FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId);

        return new DatHangViewModel
        {
            DiaChiGiaoHangId = diaChis.FirstOrDefault()?.Id ?? 0,
            DiaChis = diaChis.Select(x => new DiaChiLuaChonDatHangViewModel
            {
                Id = x.Id,
                LaMacDinh = x.LaDiaChiMacDinh,
                HienThi = $"{x.HoTenNguoiNhan} - {x.SoDienThoai}; {x.DiaChiChiTiet}, {x.PhuongXa}, {x.QuanHuyen}, {x.TinhThanh}"
            }).ToList(),
            ChiTiets = gioHang?.ChiTietGioHangs
                .Where(x => !x.SanPham.DaXoa && x.SanPham.TrangThai == "DangBan")
                .Select(x => new ChiTietGioHangViewModel
                {
                    SanPhamId = x.SanPhamId,
                    TenSanPham = x.SanPham.TenSanPham,
                    SoLuong = x.SoLuong,
                    DonGia = x.SanPham.GiaKhuyenMai ?? x.SanPham.GiaBan
                }).ToList() ?? []
        };
    }

    public async Task<KetQuaKiemTraMaGiamGiaViewModel> KiemTraMaGiamGiaAsync(
        int nguoiDungId,
        string? maGiamGia)
    {
        var gioHang = await _duLieu.GioHangs
            .Include(x => x.ChiTietGioHangs)
            .ThenInclude(x => x.SanPham)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId);

        var tamTinh = gioHang?.ChiTietGioHangs
            .Where(x => !x.SanPham.DaXoa && x.SanPham.TrangThai == "DangBan")
            .Sum(x => (x.SanPham.GiaKhuyenMai ?? x.SanPham.GiaBan) * x.SoLuong) ?? 0;

        if (tamTinh <= 0)
        {
            return TaoKetQuaKiemTra(false, "Giỏ hàng đang trống.", tamTinh, 0);
        }

        var ketQua = await TinhGiamGiaAsync(maGiamGia, tamTinh);
        if (ketQua.Loi is not null)
        {
            return TaoKetQuaKiemTra(false, ketQua.Loi, tamTinh, 0);
        }

        return TaoKetQuaKiemTra(
            true,
            $"Áp dụng mã thành công, bạn được giảm {ketQua.TienGiam:N0} đ.",
            tamTinh,
            ketQua.TienGiam);
    }

    public async Task<(string? Loi, int? DonHangId)> TaoDonAsync(
        int nguoiDungId,
        DatHangViewModel duLieu)
    {
        var phuongThucThanhToan = duLieu.PhuongThucThanhToan.Trim().ToUpperInvariant();
        if (phuongThucThanhToan is not ("COD" or "PAYOS"))
        {
            return ("Phương thức thanh toán chưa được hỗ trợ.", null);
        }

        try
        {
            var chienLuocThuLai = _duLieu.Database.CreateExecutionStrategy();
            Func<Task<(string? Loi, int? DonHangId)>> thucHienDatHang = async () =>
            {
                await using var giaoDich = await _duLieu.Database
                    .BeginTransactionAsync(IsolationLevel.Serializable);
        var diaChi = await _duLieu.DiaChiGiaoHangs.FirstOrDefaultAsync(
            x => x.Id == duLieu.DiaChiGiaoHangId && x.NguoiDungId == nguoiDungId);
        if (diaChi is null)
        {
            return ("Địa chỉ giao hàng không hợp lệ.", null);
        }

        var gioHang = await _duLieu.GioHangs
            .Include(x => x.ChiTietGioHangs)
            .ThenInclude(x => x.SanPham)
            .FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId);
        if (gioHang is null || gioHang.ChiTietGioHangs.Count == 0)
        {
            return ("Giỏ hàng đang trống.", null);
        }

        foreach (var chiTiet in gioHang.ChiTietGioHangs)
        {
            var tonKho = await _duLieu.TonKhos
                .Where(x => x.LoSanPham.SanPhamId == chiTiet.SanPhamId
                            && x.SoLuong > 0
                            && x.LoSanPham.HanSuDung.Date >= DateTime.Today)
                .SumAsync(x => x.SoLuong);
            if (chiTiet.SanPham.DaXoa
                || chiTiet.SanPham.TrangThai != "DangBan"
                || tonKho < chiTiet.SoLuong)
            {
                return ($"Sản phẩm «{chiTiet.SanPham.TenSanPham}» không đủ tồn kho.", null);
            }
        }

        var tamTinh = gioHang.ChiTietGioHangs.Sum(
            x => (x.SanPham.GiaKhuyenMai ?? x.SanPham.GiaBan) * x.SoLuong);
        MaGiamGia? ma = null;
        decimal tienGiam = 0;

        if (!string.IsNullOrWhiteSpace(duLieu.MaGiamGia))
        {
            var ketQuaGiamGia = await TinhGiamGiaAsync(duLieu.MaGiamGia, tamTinh);
            if (ketQuaGiamGia.Loi is not null)
            {
                return (ketQuaGiamGia.Loi, null);
            }

            ma = ketQuaGiamGia.Ma;
            tienGiam = ketQuaGiamGia.TienGiam;
        }

        var donHang = new DonHang
        {
            MaDonHang = $"DH{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}",
            NguoiDungId = nguoiDungId,
            MaGiamGiaId = ma?.Id,
            HoTenNguoiNhan = diaChi.HoTenNguoiNhan,
            SoDienThoai = diaChi.SoDienThoai,
            DiaChiGiaoHang = $"{diaChi.DiaChiChiTiet}, {diaChi.PhuongXa}, {diaChi.QuanHuyen}, {diaChi.TinhThanh}",
            TamTinh = tamTinh,
            PhiVanChuyen = 0,
            TienGiam = tienGiam,
            TongTien = tamTinh - tienGiam,
            PhuongThucThanhToan = phuongThucThanhToan,
            TrangThaiThanhToan = "ChoThanhToan",
            TrangThaiDonHang = "ChoXacNhan",
            GhiChu = string.IsNullOrWhiteSpace(duLieu.GhiChu) ? null : duLieu.GhiChu.Trim(),
            NgayTao = DateTime.UtcNow
        };

        foreach (var chiTiet in gioHang.ChiTietGioHangs)
        {
            var donGia = chiTiet.SanPham.GiaKhuyenMai ?? chiTiet.SanPham.GiaBan;
            donHang.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                SanPhamId = chiTiet.SanPhamId,
                TenSanPham = chiTiet.SanPham.TenSanPham,
                SoLuong = chiTiet.SoLuong,
                DonGia = donGia,
                ThanhTien = donGia * chiTiet.SoLuong
            });
        }

        var laPayOS = phuongThucThanhToan == "PAYOS";
        donHang.ThanhToans.Add(new ThanhToan
        {
            NhaCungCap = laPayOS ? "PayOS" : "COD",
            MaGiaoDich = laPayOS ? TaoOrderCodePayOS() : null,
            PhuongThuc = laPayOS ? "ChuyenKhoan" : "COD",
            SoTien = donHang.TongTien,
            TrangThai = "ChoThanhToan",
            NgayTao = DateTime.UtcNow
        });

        _duLieu.DonHangs.Add(donHang);
        if (ma is not null)
        {
            ma.SoLuotDaDung++;
            _duLieu.LichSuSuDungMaGiamGias.Add(new LichSuSuDungMaGiamGia
            {
                MaGiamGia = ma,
                NguoiDungId = nguoiDungId,
                DonHang = donHang,
                NgaySuDung = DateTime.UtcNow
            });
        }

        _duLieu.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);
        gioHang.NgayCapNhat = DateTime.UtcNow;
        await _duLieu.SaveChangesAsync();
                await giaoDich.CommitAsync();
                return (null, donHang.Id);
            };

            return await chienLuocThuLai.ExecuteAsync(thucHienDatHang);
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(
                ngoaiLe,
                "Không thể tạo đơn hàng cho người dùng {NguoiDungId}.",
                nguoiDungId);

            return ("Chưa thể đặt hàng do kết nối dữ liệu đang bận. Vui lòng thử lại sau ít phút.", null);
        }
    }

    public Task<DonHangHoanTatViewModel?> LayHoanTatAsync(int nguoiDungId, int donHangId) =>
        _duLieu.DonHangs
            .Where(x => x.Id == donHangId && x.NguoiDungId == nguoiDungId)
            .Select(x => new DonHangHoanTatViewModel
            {
                DonHangId = x.Id,
                MaDonHang = x.MaDonHang,
                TongTien = x.TongTien,
                PhuongThucThanhToan = x.PhuongThucThanhToan,
                TrangThaiThanhToan = x.TrangThaiThanhToan,
                DuongDanThanhToan = x.ThanhToans
                    .Where(t => t.NhaCungCap == "PayOS")
                    .OrderByDescending(t => t.Id)
                    .Select(t => t.DuongDanThanhToan)
                    .FirstOrDefault()
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();

    private async Task<(MaGiamGia? Ma, decimal TienGiam, string? Loi)> TinhGiamGiaAsync(
        string? maGiamGia,
        decimal tamTinh)
    {
        if (string.IsNullOrWhiteSpace(maGiamGia))
        {
            return (null, 0, "Vui lòng nhập mã giảm giá.");
        }

        var maNhap = maGiamGia.Trim().ToUpperInvariant();
        var ma = await _duLieu.MaGiamGias.FirstOrDefaultAsync(x => x.Ma == maNhap);
        var bayGio = DateTime.UtcNow;

        if (ma is null)
        {
            return (null, 0, "Mã giảm giá không tồn tại.");
        }

        if (!ma.DangHoatDong || ma.NgayBatDau > bayGio || ma.NgayKetThuc < bayGio)
        {
            return (null, 0, "Mã giảm giá chưa có hiệu lực hoặc đã hết hạn.");
        }

        if (ma.GioiHanSuDung is not null && ma.SoLuotDaDung >= ma.GioiHanSuDung)
        {
            return (null, 0, "Mã giảm giá đã hết lượt sử dụng.");
        }

        if (tamTinh < ma.GiaTriDonToiThieu)
        {
            return (null, 0, $"Đơn hàng phải từ {ma.GiaTriDonToiThieu:N0} đ để dùng mã này.");
        }

        var tienGiam = ma.LoaiGiam == "PhanTram"
            ? tamTinh * ma.GiaTriGiam / 100
            : ma.GiaTriGiam;
        if (ma.MucGiamToiDa is not null)
        {
            tienGiam = Math.Min(tienGiam, ma.MucGiamToiDa.Value);
        }

        tienGiam = Math.Min(tienGiam, tamTinh);
        return (ma, tienGiam, null);
    }

    private static KetQuaKiemTraMaGiamGiaViewModel TaoKetQuaKiemTra(
        bool hopLe,
        string thongBao,
        decimal tamTinh,
        decimal tienGiam) => new()
        {
            HopLe = hopLe,
            ThongBao = thongBao,
            TamTinh = tamTinh,
            TienGiam = tienGiam,
            TongTien = tamTinh - tienGiam
        };

    private static string TaoOrderCodePayOS() =>
        $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{Random.Shared.Next(10, 99)}";
}
