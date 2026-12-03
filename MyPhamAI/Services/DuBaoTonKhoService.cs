using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DuBaoTonKhoService : IDuBaoTonKhoService
{
    private readonly ApplicationDbContext _duLieu;

    public DuBaoTonKhoService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public async Task<DuBaoTonKhoTrangViewModel> LayKetQuaGanNhatAsync(
        int soNgayDuBao,
        CancellationToken cancellationToken = default)
    {
        soNgayDuBao = ChuanHoaSoNgay(soNgayDuBao);
        var ngayGanNhat = await _duLieu.KetQuaDuBaoTonKhos
            .Where(x => x.SoNgayDuBao == soNgayDuBao)
            .MaxAsync(x => (DateTime?)x.NgayTao, cancellationToken);

        if (ngayGanNhat is null) return new DuBaoTonKhoTrangViewModel { SoNgayDuBao = soNgayDuBao };

        var moc = ngayGanNhat.Value.AddSeconds(-1);
        var ketQuas = await _duLieu.KetQuaDuBaoTonKhos
            .Include(x => x.SanPham)
            .Where(x => x.SoNgayDuBao == soNgayDuBao && x.NgayTao >= moc)
            .OrderByDescending(x => x.MucDoCanhBao == "KhanCap")
            .ThenByDescending(x => x.MucDoCanhBao == "Cao")
            .ThenByDescending(x => x.SoLuongDeXuatNhap)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var ids = ketQuas.Select(x => x.SanPhamId).Distinct().ToList();
        var mocLichSu = DateTime.UtcNow.AddDays(-90);
        var soGiaoDich = await _duLieu.LichSuTonKhos
            .Where(x => ids.Contains(x.SanPhamId)
                        && x.NgayTao >= mocLichSu
                        && x.SoLuongThayDoi < 0
                        && x.LoaiGiaoDich == "XuatKho")
            .GroupBy(x => x.SanPhamId)
            .Select(x => new { SanPhamId = x.Key, SoLan = x.Count() })
            .ToDictionaryAsync(x => x.SanPhamId, x => x.SoLan, cancellationToken);

        var dongKetQua = ketQuas.Select(ChuyenDoi).ToList();
        foreach (var dong in dongKetQua)
        {
            var soLan = soGiaoDich.GetValueOrDefault(dong.SanPhamId);
            dong.DoTinCay = Math.Clamp(35 + Math.Min(soLan, 20) * 3, 35, 95);
        }

        return new DuBaoTonKhoTrangViewModel
        {
            SoNgayDuBao = soNgayDuBao,
            NgayChayGanNhat = ngayGanNhat,
            KetQuas = dongKetQua
        };
    }

    public async Task<DuBaoTonKhoTrangViewModel> ChayDuBaoAsync(
        int soNgayDuBao,
        CancellationToken cancellationToken = default)
    {
        soNgayDuBao = ChuanHoaSoNgay(soNgayDuBao);
        var hienTai = DateTime.UtcNow;
        var batDau = hienTai.AddDays(-90);

        var sanPhams = await _duLieu.SanPhams
            .Where(x => !x.DaXoa && x.TrangThai == "DangBan")
            .Select(x => new
            {
                x.Id,
                x.MaSanPham,
                x.TenSanPham,
                x.MucTonToiThieu,
                TonHienTai = _duLieu.TonKhos
                    .Where(t => t.LoSanPham.SanPhamId == x.Id
                                && t.SoLuong > 0
                                && t.LoSanPham.HanSuDung >= hienTai.Date)
                    .Sum(t => (int?)t.SoLuong) ?? 0
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var giaoDichXuats = await _duLieu.LichSuTonKhos
            .Where(x => x.NgayTao >= batDau && x.SoLuongThayDoi < 0 && x.LoaiGiaoDich == "XuatKho")
            .Select(x => new { x.SanPhamId, x.SoLuongThayDoi, x.NgayTao })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var ketQuas = new List<DuBaoTonKhoDongViewModel>();
        foreach (var sanPham in sanPhams)
        {
            var lichSu = giaoDichXuats.Where(x => x.SanPhamId == sanPham.Id).ToList();
            var gan30 = lichSu.Where(x => x.NgayTao >= hienTai.AddDays(-30)).Sum(x => -x.SoLuongThayDoi);
            var truoc30 = lichSu.Where(x => x.NgayTao >= hienTai.AddDays(-60) && x.NgayTao < hienTai.AddDays(-30)).Sum(x => -x.SoLuongThayDoi);
            var cu30 = lichSu.Where(x => x.NgayTao < hienTai.AddDays(-60)).Sum(x => -x.SoLuongThayDoi);

            var trungBinhNgay = (gan30 * .60m + truoc30 * .30m + cu30 * .10m) / 30m;
            var xuHuong = truoc30 > 0 ? Math.Clamp((decimal)gan30 / truoc30, .70m, 1.50m) : gan30 > 0 ? 1.15m : 1m;
            var nhuCau = decimal.Round(trungBinhNgay * soNgayDuBao * xuHuong, 2);
            var tonAnToan = Math.Max(sanPham.MucTonToiThieu, (int)Math.Ceiling(trungBinhNgay * 7));
            var deXuat = Math.Max(0, (int)Math.Ceiling(nhuCau) + tonAnToan - sanPham.TonHienTai);
            decimal? soNgayCon = trungBinhNgay > 0
                ? decimal.Round(sanPham.TonHienTai / trungBinhNgay, 1)
                : null;
            var canhBao = XacDinhCanhBao(sanPham.TonHienTai, tonAnToan, soNgayCon, deXuat);
            var ngayCoDuLieu = lichSu.Select(x => x.NgayTao.Date).Distinct().Count();
            var doTinCay = Math.Clamp(35 + ngayCoDuLieu * 5 + Math.Min(lichSu.Count, 10) * 2, 35, 95);

            ketQuas.Add(new DuBaoTonKhoDongViewModel
            {
                SanPhamId = sanPham.Id,
                MaSanPham = sanPham.MaSanPham,
                TenSanPham = sanPham.TenSanPham,
                TonHienTai = sanPham.TonHienTai,
                BanTrungBinhNgay = decimal.Round(trungBinhNgay, 2),
                NhuCauDuBao = nhuCau,
                TonAnToan = tonAnToan,
                SoLuongDeXuatNhap = deXuat,
                SoNgayConHang = soNgayCon,
                MucDoCanhBao = canhBao,
                DoTinCay = doTinCay,
                NgayDuBao = hienTai
            });
        }

        var banGhi = ketQuas.Select(x => new KetQuaDuBaoTonKho
        {
            SanPhamId = x.SanPhamId,
            NgayDuBao = hienTai,
            SoNgayDuBao = soNgayDuBao,
            TonHienTai = x.TonHienTai,
            NhuCauDuBao = x.NhuCauDuBao,
            TonAnToan = x.TonAnToan,
            SoLuongDeXuatNhap = x.SoLuongDeXuatNhap,
            MucDoCanhBao = x.MucDoCanhBao,
            ThuatToan = "WMA-90 + Trend + SafetyStock",
            NgayTao = hienTai
        });
        _duLieu.KetQuaDuBaoTonKhos.AddRange(banGhi);
        await _duLieu.SaveChangesAsync(cancellationToken);

        return new DuBaoTonKhoTrangViewModel
        {
            SoNgayDuBao = soNgayDuBao,
            NgayChayGanNhat = hienTai,
            KetQuas = SapXep(ketQuas)
        };
    }

    private static int ChuanHoaSoNgay(int soNgay) => soNgay is 7 or 14 or 30 or 60 or 90 ? soNgay : 30;

    private static string XacDinhCanhBao(int ton, int tonAnToan, decimal? soNgayCon, int deXuat) =>
        ton == 0 || soNgayCon is <= 7 ? "KhanCap"
        : soNgayCon is <= 14 || ton <= tonAnToan ? "Cao"
        : soNgayCon is <= 30 || deXuat > 0 ? "TrungBinh"
        : "BinhThuong";

    private static List<DuBaoTonKhoDongViewModel> SapXep(IEnumerable<DuBaoTonKhoDongViewModel> items) =>
        items.OrderBy(x => x.MucDoCanhBao switch { "KhanCap" => 0, "Cao" => 1, "TrungBinh" => 2, _ => 3 })
            .ThenByDescending(x => x.SoLuongDeXuatNhap).ToList();

    private static DuBaoTonKhoDongViewModel ChuyenDoi(KetQuaDuBaoTonKho x)
    {
        var trungBinh = x.SoNgayDuBao > 0 ? x.NhuCauDuBao / x.SoNgayDuBao : 0;
        return new DuBaoTonKhoDongViewModel
        {
            SanPhamId = x.SanPhamId,
            MaSanPham = x.SanPham.MaSanPham,
            TenSanPham = x.SanPham.TenSanPham,
            TonHienTai = x.TonHienTai,
            BanTrungBinhNgay = decimal.Round(trungBinh, 2),
            NhuCauDuBao = x.NhuCauDuBao,
            TonAnToan = x.TonAnToan,
            SoLuongDeXuatNhap = x.SoLuongDeXuatNhap,
            SoNgayConHang = trungBinh > 0 ? decimal.Round(x.TonHienTai / trungBinh, 1) : null,
            MucDoCanhBao = x.MucDoCanhBao,
            DoTinCay = 35,
            NgayDuBao = x.NgayDuBao
        };
    }
}
