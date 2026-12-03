using System.Data;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class PhieuXuatQuanTriService : IPhieuXuatQuanTriService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly ILogger<PhieuXuatQuanTriService> _ghiNhatKy;

    public PhieuXuatQuanTriService(
        ApplicationDbContext duLieu,
        ILogger<PhieuXuatQuanTriService> ghiNhatKy)
    {
        _duLieu = duLieu;
        _ghiNhatKy = ghiNhatKy;
    }

    public Task<List<PhieuXuat>> LayDanhSachAsync() =>
        _duLieu.PhieuXuats
            .Include(x => x.Kho)
            .Include(x => x.NhanVien)
            .Include(x => x.ChiTietPhieuXuats)
            .OrderByDescending(x => x.NgayTao)
            .AsNoTracking()
            .ToListAsync();

    public Task<List<Kho>> LayKhosAsync() =>
        _duLieu.Khos
            .Where(x => x.DangHoatDong)
            .OrderBy(x => x.TenKho)
            .AsNoTracking()
            .ToListAsync();

    public async Task<List<SanPham>> LaySanPhamsCoTonAsync(int? khoId)
    {
        var truyVan = _duLieu.TonKhos
            .Include(x => x.LoSanPham)
            .ThenInclude(x => x.SanPham)
            .Where(x => x.SoLuong > 0 && x.LoSanPham.HanSuDung.Date >= DateTime.Today);

        if (khoId is not null)
        {
            truyVan = truyVan.Where(x => x.KhoId == khoId);
        }

        return await truyVan
            .Select(x => x.LoSanPham.SanPham)
            .Distinct()
            .OrderBy(x => x.TenSanPham)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<string?> TaoAsync(PhieuXuatTaoViewModel duLieu, int nguoiThucHienId) =>
        ThucThiCoThuLaiAsync(async () =>
        {
            var hopLe = await _duLieu.Khos.AnyAsync(x =>
                    x.Id == duLieu.KhoId && x.DangHoatDong)
                && await _duLieu.SanPhams.AnyAsync(x =>
                    x.Id == duLieu.SanPhamId && !x.DaXoa);
            if (!hopLe)
            {
                return "Dữ liệu phiếu xuất không hợp lệ.";
            }

            await using var giaoDich = await _duLieu.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var danhSachTon = await _duLieu.TonKhos
                .Include(x => x.LoSanPham)
                .Where(x => x.KhoId == duLieu.KhoId
                            && x.LoSanPham.SanPhamId == duLieu.SanPhamId
                            && x.SoLuong > 0
                            && x.LoSanPham.HanSuDung.Date >= DateTime.Today)
                .OrderBy(x => x.LoSanPham.HanSuDung)
                .ToListAsync();

            if (danhSachTon.Sum(x => x.SoLuong) < duLieu.SoLuong)
            {
                return "Tồn khả dụng không đủ hoặc lô đã hết hạn.";
            }

            var ngayTao = DateTime.UtcNow;
            var maPhieu = $"PX{ngayTao:yyyyMMddHHmmssfff}";
            var phieuXuat = new PhieuXuat
            {
                MaPhieuXuat = maPhieu,
                KhoId = duLieu.KhoId,
                NhanVienId = nguoiThucHienId,
                TrangThai = "DaXacNhan",
                GhiChu = duLieu.GhiChu?.Trim(),
                NgayTao = ngayTao,
                NgayXacNhan = ngayTao
            };
            _duLieu.PhieuXuats.Add(phieuXuat);
            await _duLieu.SaveChangesAsync();

            var soLuongConLai = duLieu.SoLuong;
            foreach (var tonKho in danhSachTon)
            {
                if (soLuongConLai == 0) break;

                var soLuongLay = Math.Min(tonKho.SoLuong, soLuongConLai);
                TruTonTheoLo(
                    tonKho,
                    phieuXuat.Id,
                    duLieu.SanPhamId,
                    soLuongLay,
                    maPhieu,
                    nguoiThucHienId,
                    duLieu.GhiChu?.Trim());
                soLuongConLai -= soLuongLay;
            }

            await _duLieu.SaveChangesAsync();
            await giaoDich.CommitAsync();
            return null;
        }, "tạo phiếu xuất thủ công");

    public async Task<XuatKhoDonHangViewModel?> LayDonDeXuatKhoAsync(int donHangId)
    {
        var donHang = await _duLieu.DonHangs
            .Include(x => x.ChiTietDonHangs)
            .ThenInclude(x => x.SanPham)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == donHangId);

        if (donHang is null || !DuocPhepXuatKho(donHang.TrangThaiDonHang))
        {
            return null;
        }

        return new XuatKhoDonHangViewModel
        {
            DonHangId = donHang.Id,
            MaDonHang = donHang.MaDonHang,
            KhachHang = donHang.HoTenNguoiNhan,
            TrangThaiDonHang = donHang.TrangThaiDonHang,
            Khos = await _duLieu.Khos
                .Where(x => x.DangHoatDong)
                .OrderBy(x => x.TenKho)
                .Select(x => new KhoLuaChonXuatKhoViewModel
                {
                    Id = x.Id,
                    TenKho = x.TenKho
                })
                .ToListAsync(),
            ChiTiets = donHang.ChiTietDonHangs.Select(x =>
                new XuatKhoDonHangChiTietViewModel
                {
                    SanPhamId = x.SanPhamId,
                    TenSanPham = x.TenSanPham,
                    MaVach = x.SanPham.MaVach,
                    SoLuongCanXuat = x.SoLuong
                }).ToList()
        };
    }

    public async Task<(string? Loi, XuatKhoDonHangChiTietViewModel? SanPham)>
        KiemTraMaVachDonHangAsync(int donHangId, string maVach)
    {
        if (string.IsNullOrWhiteSpace(maVach))
        {
            return ("Hãy nhập hoặc quét mã vạch.", null);
        }

        var donHang = await _duLieu.DonHangs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == donHangId);
        if (donHang is null || !DuocPhepXuatKho(donHang.TrangThaiDonHang))
        {
            return ("Đơn hàng không còn ở trạng thái được phép xuất kho.", null);
        }

        var chiTiet = await _duLieu.ChiTietDonHangs
            .Include(x => x.SanPham)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DonHangId == donHangId
                                      && x.SanPham.MaVach == maVach.Trim());
        if (chiTiet is null)
        {
            return ("Mã vạch không thuộc đơn hàng này.", null);
        }

        return (null, new XuatKhoDonHangChiTietViewModel
        {
            SanPhamId = chiTiet.SanPhamId,
            TenSanPham = chiTiet.TenSanPham,
            MaVach = chiTiet.SanPham.MaVach,
            SoLuongCanXuat = chiTiet.SoLuong
        });
    }

    public Task<string?> XacNhanXuatDonHangAsync(
        XuatKhoDonHangXacNhanViewModel duLieu,
        int nguoiThucHienId) =>
        ThucThiCoThuLaiAsync(async () =>
        {
            if (duLieu.KhoId <= 0 || !await _duLieu.Khos.AnyAsync(x =>
                    x.Id == duLieu.KhoId && x.DangHoatDong))
            {
                return "Kho xuất không hợp lệ.";
            }

            await using var giaoDich = await _duLieu.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var donHang = await _duLieu.DonHangs
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.Id == duLieu.DonHangId);
            if (donHang is null)
            {
                return "Không tìm thấy đơn hàng.";
            }

            if (!DuocPhepXuatKho(donHang.TrangThaiDonHang))
            {
                return "Đơn hàng không còn ở trạng thái được phép xuất kho.";
            }

            if (donHang.PhuongThucThanhToan == "PAYOS"
                && donHang.TrangThaiThanhToan != "DaThanhToan")
            {
                return "Đơn chuyển khoản PayOS chưa thanh toán, chưa thể xuất kho.";
            }

            var daQuet = duLieu.ChiTiets
                .GroupBy(x => x.SanPhamId)
                .ToDictionary(x => x.Key, x => x.Sum(y => y.SoLuongCanXuat));
            var quetDu = daQuet.Count == donHang.ChiTietDonHangs.Count
                && donHang.ChiTietDonHangs.All(x =>
                    daQuet.TryGetValue(x.SanPhamId, out var soLuong) && soLuong == x.SoLuong);
            if (!quetDu)
            {
                return "Số lượng quét chưa khớp hoàn toàn với chi tiết đơn hàng.";
            }

            var sanPhamIds = donHang.ChiTietDonHangs.Select(x => x.SanPhamId).ToList();
            var danhSachTon = await _duLieu.TonKhos
                .Include(x => x.LoSanPham)
                .Where(x => x.KhoId == duLieu.KhoId
                            && sanPhamIds.Contains(x.LoSanPham.SanPhamId)
                            && x.SoLuong > 0
                            && x.LoSanPham.HanSuDung.Date >= DateTime.Today)
                .OrderBy(x => x.LoSanPham.HanSuDung)
                .ToListAsync();

            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                var tonKhaDung = danhSachTon
                    .Where(x => x.LoSanPham.SanPhamId == chiTiet.SanPhamId)
                    .Sum(x => x.SoLuong);
                if (tonKhaDung < chiTiet.SoLuong)
                {
                    return $"Kho không đủ tồn cho sản phẩm «{chiTiet.TenSanPham}».";
                }
            }

            var ngayTao = DateTime.UtcNow;
            var maPhieu = $"PX{ngayTao:yyyyMMddHHmmssfff}";
            var phieuXuat = new PhieuXuat
            {
                MaPhieuXuat = maPhieu,
                KhoId = duLieu.KhoId,
                NhanVienId = nguoiThucHienId,
                DonHangId = donHang.Id,
                TrangThai = "DaXacNhan",
                GhiChu = $"Xuất kho cho đơn hàng {donHang.MaDonHang} qua quét mã vạch.",
                NgayTao = ngayTao,
                NgayXacNhan = ngayTao
            };
            _duLieu.PhieuXuats.Add(phieuXuat);
            await _duLieu.SaveChangesAsync();

            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                var soLuongConLai = chiTiet.SoLuong;
                foreach (var tonKho in danhSachTon.Where(x =>
                             x.LoSanPham.SanPhamId == chiTiet.SanPhamId))
                {
                    if (soLuongConLai == 0) break;

                    var soLuongLay = Math.Min(tonKho.SoLuong, soLuongConLai);
                    TruTonTheoLo(
                        tonKho,
                        phieuXuat.Id,
                        chiTiet.SanPhamId,
                        soLuongLay,
                        maPhieu,
                        nguoiThucHienId,
                        $"Xuất cho đơn {donHang.MaDonHang}");
                    soLuongConLai -= soLuongLay;
                }
            }

            donHang.TrangThaiDonHang = "DangGiao";
            donHang.NgayCapNhat = DateTime.UtcNow;
            await _duLieu.SaveChangesAsync();
            await giaoDich.CommitAsync();
            return null;
        }, $"xuất kho đơn hàng {duLieu.DonHangId}");

    private async Task<string?> ThucThiCoThuLaiAsync(
        Func<Task<string?>> thaoTac,
        string tenThaoTac)
    {
        try
        {
            var chienLuocThuLai = _duLieu.Database.CreateExecutionStrategy();
            return await chienLuocThuLai.ExecuteAsync(thaoTac);
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(ngoaiLe, "Không thể {TenThaoTac}.", tenThaoTac);
            return "Chưa thể xuất kho do kết nối dữ liệu đang bận. Vui lòng thử lại sau ít phút.";
        }
    }

    private void TruTonTheoLo(
        TonKho tonKho,
        int phieuXuatId,
        int sanPhamId,
        int soLuongLay,
        string maPhieu,
        int nguoiThucHienId,
        string? ghiChu)
    {
        var soLuongTruoc = tonKho.SoLuong;
        tonKho.SoLuong -= soLuongLay;
        tonKho.NgayCapNhat = DateTime.UtcNow;

        _duLieu.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat
        {
            PhieuXuatId = phieuXuatId,
            SanPhamId = sanPhamId,
            LoSanPhamId = tonKho.LoSanPhamId,
            SoLuong = soLuongLay
        });
        _duLieu.LichSuTonKhos.Add(new LichSuTonKho
        {
            KhoId = tonKho.KhoId,
            SanPhamId = sanPhamId,
            LoSanPhamId = tonKho.LoSanPhamId,
            LoaiGiaoDich = "XuatKho",
            SoLuongTruoc = soLuongTruoc,
            SoLuongThayDoi = -soLuongLay,
            SoLuongSau = tonKho.SoLuong,
            LoaiChungTu = "PhieuXuat",
            MaChungTu = maPhieu,
            NhanVienId = nguoiThucHienId,
            GhiChu = ghiChu,
            NgayTao = DateTime.UtcNow
        });
    }

    private static bool DuocPhepXuatKho(string trangThai) =>
        trangThai is "ChoXacNhan" or "DaXacNhan";
}
