using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Helpers;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DanhMucQuanTriService : IDanhMucQuanTriService
{
    private readonly ApplicationDbContext _duLieu;

    public DanhMucQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public Task<List<DanhMuc>> LayDanhSachAsync() => _duLieu.DanhMucs
        .Where(x => !x.DaXoa).OrderBy(x => x.TenDanhMuc).AsNoTracking().ToListAsync();

    public Task<DanhMuc?> LayTheoIdAsync(int id) => _duLieu.DanhMucs
        .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);

    public async Task<string?> LuuAsync(DanhMucChinhSuaViewModel duLieu)
    {
        var duongDan = DuongDanHelper.Tao(string.IsNullOrWhiteSpace(duLieu.DuongDan) ? duLieu.TenDanhMuc : duLieu.DuongDan);
        if (string.IsNullOrWhiteSpace(duongDan)) return "Đường dẫn không hợp lệ.";

        var trungDuongDan = await _duLieu.DanhMucs.AnyAsync(x => x.DuongDan == duongDan && x.Id != duLieu.Id);
        if (trungDuongDan) return "Đường dẫn đã tồn tại. Hãy nhập tên hoặc đường dẫn khác.";

        var danhMuc = duLieu.Id == 0 ? new DanhMuc { NgayTao = DateTime.UtcNow } :
            await _duLieu.DanhMucs.FirstOrDefaultAsync(x => x.Id == duLieu.Id && !x.DaXoa);
        if (danhMuc is null) return "Không tìm thấy danh mục.";

        danhMuc.TenDanhMuc = duLieu.TenDanhMuc.Trim();
        danhMuc.DuongDan = duongDan;
        danhMuc.MoTa = duLieu.MoTa?.Trim();
        danhMuc.HinhAnh = duLieu.HinhAnh?.Trim();
        danhMuc.HienThi = duLieu.HienThi;
        if (duLieu.Id == 0) _duLieu.DanhMucs.Add(danhMuc);
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> DoiTrangThaiHienThiAsync(int id)
    {
        var danhMuc = await _duLieu.DanhMucs.FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (danhMuc is null) return "Không tìm thấy danh mục.";
        danhMuc.HienThi = !danhMuc.HienThi;
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> XoaMemAsync(int id)
    {
        var danhMuc = await _duLieu.DanhMucs.Include(x => x.SanPhams).FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (danhMuc is null) return "Không tìm thấy danh mục.";
        if (danhMuc.SanPhams.Any(x => !x.DaXoa)) return "Không thể xóa danh mục đang có sản phẩm.";
        danhMuc.DaXoa = true;
        danhMuc.HienThi = false;
        await _duLieu.SaveChangesAsync();
        return null;
    }
}
