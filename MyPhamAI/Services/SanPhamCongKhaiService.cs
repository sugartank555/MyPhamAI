using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class SanPhamCongKhaiService : ISanPhamCongKhaiService
{
    private readonly ApplicationDbContext _duLieu;

    public SanPhamCongKhaiService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public async Task<SanPhamCongKhaiViewModel> LayDanhSachAsync(
        string? tuKhoa,
        int? danhMucId,
        int? thuongHieuId,
        int? loaiDaId,
        int? congDungId,
        decimal? giaTu,
        decimal? giaDen,
        string? sapXep,
        int trang,
        string? cauHoiAI = null)
    {
        var truyVan = _duLieu.SanPhams
            .Include(x => x.DanhMuc)
            .Include(x => x.ThuongHieu)
            .Include(x => x.HinhAnhSanPhams)
            .Where(x => !x.DaXoa
                        && x.TrangThai == "DangBan"
                        && x.DanhMuc.HienThi
                        && !x.DanhMuc.DaXoa
                        && x.ThuongHieu.HienThi
                        && !x.ThuongHieu.DaXoa);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tu = tuKhoa.Trim();
            truyVan = truyVan.Where(x =>
                x.TenSanPham.Contains(tu)
                || x.ThuongHieu.TenThuongHieu.Contains(tu)
                || x.DanhMuc.TenDanhMuc.Contains(tu)
                || (x.ThanhPhan != null && x.ThanhPhan.Contains(tu))
                || x.SanPhamThanhPhans.Any(y => y.ThanhPhan.TenThanhPhan.Contains(tu)));
        }

        if (danhMucId is not null) truyVan = truyVan.Where(x => x.DanhMucId == danhMucId);
        if (thuongHieuId is not null) truyVan = truyVan.Where(x => x.ThuongHieuId == thuongHieuId);
        if (loaiDaId is not null) truyVan = truyVan.Where(x => x.SanPhamLoaiDas.Any(y => y.LoaiDaId == loaiDaId));
        if (congDungId is not null) truyVan = truyVan.Where(x => x.SanPhamCongDungs.Any(y => y.CongDungId == congDungId));
        if (giaTu is >= 0) truyVan = truyVan.Where(x => (x.GiaKhuyenMai ?? x.GiaBan) >= giaTu);
        if (giaDen is >= 0) truyVan = truyVan.Where(x => (x.GiaKhuyenMai ?? x.GiaBan) <= giaDen);

        truyVan = sapXep switch
        {
            "gia-tang" => truyVan.OrderBy(x => x.GiaKhuyenMai ?? x.GiaBan),
            "gia-giam" => truyVan.OrderByDescending(x => x.GiaKhuyenMai ?? x.GiaBan),
            "noi-bat" => truyVan.OrderByDescending(x => x.NoiBat).ThenByDescending(x => x.NgayTao),
            _ => truyVan.OrderByDescending(x => x.NgayTao)
        };

        const int kichThuocTrang = 12;
        var tong = await truyVan.CountAsync();
        var tongTrang = Math.Max(1, (int)Math.Ceiling(tong / (double)kichThuocTrang));
        trang = Math.Clamp(trang, 1, tongTrang);

        return new SanPhamCongKhaiViewModel
        {
            TuKhoa = tuKhoa,
            DanhMucId = danhMucId,
            ThuongHieuId = thuongHieuId,
            LoaiDaId = loaiDaId,
            CongDungId = congDungId,
            GiaTu = giaTu,
            GiaDen = giaDen,
            SapXep = sapXep,
            CauHoiAI = string.IsNullOrWhiteSpace(cauHoiAI) ? null : cauHoiAI.Trim(),
            Trang = trang,
            TongTrang = tongTrang,
            SanPhams = await truyVan.Skip((trang - 1) * kichThuocTrang).Take(kichThuocTrang)
                .Select(x => new SanPhamDanhSachViewModel
                {
                    Id = x.Id,
                    TenSanPham = x.TenSanPham,
                    DuongDan = x.DuongDan,
                    TenThuongHieu = x.ThuongHieu.TenThuongHieu,
                    TenDanhMuc = x.DanhMuc.TenDanhMuc,
                    GiaBan = x.GiaBan,
                    GiaKhuyenMai = x.GiaKhuyenMai,
                    AnhChinh = x.HinhAnhSanPhams.OrderByDescending(a => a.LaAnhChinh)
                        .ThenBy(a => a.ThuTu)
                        .Select(a => a.DuongDan)
                        .FirstOrDefault()
                })
                .AsNoTracking()
                .ToListAsync(),
            DanhMucs = await _duLieu.DanhMucs.Where(x => !x.DaXoa && x.HienThi)
                .OrderBy(x => x.TenDanhMuc)
                .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenDanhMuc })
                .AsNoTracking()
                .ToListAsync(),
            ThuongHieus = await _duLieu.ThuongHieus.Where(x => !x.DaXoa && x.HienThi)
                .OrderBy(x => x.TenThuongHieu)
                .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenThuongHieu })
                .AsNoTracking()
                .ToListAsync(),
            LoaiDas = await _duLieu.LoaiDas.OrderBy(x => x.TenLoaiDa)
                .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenLoaiDa })
                .ToListAsync(),
            CongDungs = await _duLieu.CongDungs.OrderBy(x => x.TenCongDung)
                .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenCongDung })
                .ToListAsync()
        };
    }

    public async Task<DuLieuTimKiemAIViewModel> LayDuLieuTimKiemAIAsync() => new()
    {
        DanhMucs = await _duLieu.DanhMucs.Where(x => !x.DaXoa && x.HienThi)
            .OrderBy(x => x.TenDanhMuc)
            .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenDanhMuc })
            .AsNoTracking().ToListAsync(),
        ThuongHieus = await _duLieu.ThuongHieus.Where(x => !x.DaXoa && x.HienThi)
            .OrderBy(x => x.TenThuongHieu)
            .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenThuongHieu })
            .AsNoTracking().ToListAsync(),
        LoaiDas = await _duLieu.LoaiDas.OrderBy(x => x.TenLoaiDa)
            .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenLoaiDa })
            .AsNoTracking().ToListAsync(),
        CongDungs = await _duLieu.CongDungs.OrderBy(x => x.TenCongDung)
            .Select(x => new DanhMucLuaChonViewModel { Id = x.Id, Ten = x.TenCongDung })
            .AsNoTracking().ToListAsync()
    };

    public Task<SanPham?> LayChiTietAsync(string duongDan) =>
        _duLieu.SanPhams
            .Include(x => x.DanhMuc)
            .Include(x => x.ThuongHieu)
            .Include(x => x.HinhAnhSanPhams)
            .Include(x => x.SanPhamLoaiDas).ThenInclude(x => x.LoaiDa)
            .Include(x => x.SanPhamCongDungs).ThenInclude(x => x.CongDung)
            .Include(x => x.DanhGias.Where(d => d.TrangThai == "HienThi")).ThenInclude(x => x.NguoiDung)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DuongDan == duongDan && !x.DaXoa && x.TrangThai == "DangBan");
}
