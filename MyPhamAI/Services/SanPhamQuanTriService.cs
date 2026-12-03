using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Helpers;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class SanPhamQuanTriService : ISanPhamQuanTriService
{
    private readonly ApplicationDbContext _duLieu;
    public SanPhamQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public Task<List<SanPham>> LayDanhSachAsync(string? tuKhoa)
    {
        var truyVan = _duLieu.SanPhams.Include(x => x.DanhMuc).Include(x => x.ThuongHieu).Where(x => !x.DaXoa);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var giaTri = tuKhoa.Trim();
            truyVan = truyVan.Where(x => x.TenSanPham.Contains(giaTri) || x.MaSanPham.Contains(giaTri) || (x.MaVach != null && x.MaVach.Contains(giaTri)));
        }
        return truyVan.OrderByDescending(x => x.NgayTao).AsNoTracking().ToListAsync();
    }

    public Task<SanPham?> LayTheoIdAsync(int id) => _duLieu.SanPhams.Include(x => x.SanPhamLoaiDas).Include(x => x.SanPhamCongDungs).Include(x => x.SanPhamThanhPhans).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
    public Task<List<DanhMuc>> LayDanhMucsAsync() => _duLieu.DanhMucs.Where(x => !x.DaXoa).OrderBy(x => x.TenDanhMuc).AsNoTracking().ToListAsync();
    public Task<List<ThuongHieu>> LayThuongHieusAsync() => _duLieu.ThuongHieus.Where(x => !x.DaXoa).OrderBy(x => x.TenThuongHieu).AsNoTracking().ToListAsync();
    public Task<List<LoaiDa>> LayLoaiDasAsync() => _duLieu.LoaiDas.OrderBy(x => x.TenLoaiDa).AsNoTracking().ToListAsync();
    public Task<List<CongDung>> LayCongDungsAsync() => _duLieu.CongDungs.OrderBy(x => x.TenCongDung).AsNoTracking().ToListAsync();
    public Task<List<ThanhPhan>> LayThanhPhansAsync() => _duLieu.ThanhPhans.OrderBy(x => x.TenThanhPhan).AsNoTracking().ToListAsync();

    public async Task<string?> LuuAsync(SanPhamChinhSuaViewModel duLieu)
    {
        var maSanPham = duLieu.MaSanPham.Trim().ToUpperInvariant();
        var duongDan = DuongDanHelper.Tao(string.IsNullOrWhiteSpace(duLieu.DuongDan) ? duLieu.TenSanPham : duLieu.DuongDan);
        if (string.IsNullOrWhiteSpace(duongDan)) return "Đường dẫn không hợp lệ.";
        if (duLieu.GiaKhuyenMai is > 0 && duLieu.GiaKhuyenMai >= duLieu.GiaBan) return "Giá khuyến mãi phải nhỏ hơn giá bán.";
        if (!await _duLieu.DanhMucs.AnyAsync(x => x.Id == duLieu.DanhMucId && !x.DaXoa) || !await _duLieu.ThuongHieus.AnyAsync(x => x.Id == duLieu.ThuongHieuId && !x.DaXoa)) return "Danh mục hoặc thương hiệu không hợp lệ.";
        if (await _duLieu.SanPhams.AnyAsync(x => x.MaSanPham == maSanPham && x.Id != duLieu.Id)) return "Mã sản phẩm đã tồn tại.";
        if (await _duLieu.SanPhams.AnyAsync(x => x.DuongDan == duongDan && x.Id != duLieu.Id)) return "Đường dẫn đã tồn tại.";
        if (!string.IsNullOrWhiteSpace(duLieu.MaVach) && await _duLieu.SanPhams.AnyAsync(x => x.MaVach == duLieu.MaVach.Trim() && x.Id != duLieu.Id)) return "Mã vạch đã tồn tại.";

        var sanPham = duLieu.Id == 0 ? new SanPham { NgayTao = DateTime.UtcNow } : await _duLieu.SanPhams.FirstOrDefaultAsync(x => x.Id == duLieu.Id && !x.DaXoa);
        if (sanPham is null) return "Không tìm thấy sản phẩm.";
        sanPham.MaSanPham = maSanPham; sanPham.MaVach = duLieu.MaVach?.Trim(); sanPham.TenSanPham = duLieu.TenSanPham.Trim(); sanPham.DuongDan = duongDan;
        sanPham.DanhMucId = duLieu.DanhMucId; sanPham.ThuongHieuId = duLieu.ThuongHieuId; sanPham.MoTaNgan = duLieu.MoTaNgan?.Trim(); sanPham.MoTaChiTiet = duLieu.MoTaChiTiet?.Trim(); sanPham.ThanhPhan = duLieu.ThanhPhan?.Trim(); sanPham.HuongDanSuDung = duLieu.HuongDanSuDung?.Trim();
        sanPham.XuatXu = duLieu.XuatXu?.Trim(); sanPham.DungTich = duLieu.DungTich?.Trim(); sanPham.DonVi = duLieu.DonVi?.Trim(); sanPham.GiaBan = duLieu.GiaBan; sanPham.GiaKhuyenMai = duLieu.GiaKhuyenMai; sanPham.GiaNhapThamKhao = duLieu.GiaNhapThamKhao; sanPham.MucTonToiThieu = duLieu.MucTonToiThieu; sanPham.TrangThai = duLieu.TrangThai; sanPham.NoiBat = duLieu.NoiBat; sanPham.SanPhamMoi = duLieu.SanPhamMoi; sanPham.NgayCapNhat = DateTime.UtcNow;
        if (duLieu.Id == 0) _duLieu.SanPhams.Add(sanPham);
        else
        {
            _duLieu.SanPhamLoaiDas.RemoveRange(_duLieu.SanPhamLoaiDas.Where(x => x.SanPhamId == sanPham.Id));
            _duLieu.SanPhamCongDungs.RemoveRange(_duLieu.SanPhamCongDungs.Where(x => x.SanPhamId == sanPham.Id));
            _duLieu.SanPhamThanhPhans.RemoveRange(_duLieu.SanPhamThanhPhans.Where(x => x.SanPhamId == sanPham.Id));
        }
        await _duLieu.SaveChangesAsync();
        _duLieu.SanPhamLoaiDas.AddRange(duLieu.LoaiDaIds.Distinct().Select(id => new SanPhamLoaiDa { SanPhamId = sanPham.Id, LoaiDaId = id }));
        _duLieu.SanPhamCongDungs.AddRange(duLieu.CongDungIds.Distinct().Select(id => new SanPhamCongDung { SanPhamId = sanPham.Id, CongDungId = id }));
        _duLieu.SanPhamThanhPhans.AddRange(duLieu.ThanhPhanIds.Distinct().Select(id => new SanPhamThanhPhan { SanPhamId = sanPham.Id, ThanhPhanId = id }));
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> XoaMemAsync(int id)
    {
        var sanPham = await _duLieu.SanPhams.FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (sanPham is null) return "Không tìm thấy sản phẩm.";
        sanPham.DaXoa = true; sanPham.TrangThai = "NgungBan"; sanPham.NgayCapNhat = DateTime.UtcNow;
        await _duLieu.SaveChangesAsync();
        return null;
    }
}
