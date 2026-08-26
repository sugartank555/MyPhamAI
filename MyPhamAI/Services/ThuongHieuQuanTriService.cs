using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Helpers;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class ThuongHieuQuanTriService : IThuongHieuQuanTriService
{
    private readonly ApplicationDbContext _duLieu;

    public ThuongHieuQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public Task<List<ThuongHieu>> LayDanhSachAsync() => _duLieu.ThuongHieus
        .Where(x => !x.DaXoa).OrderBy(x => x.TenThuongHieu).AsNoTracking().ToListAsync();

    public Task<ThuongHieu?> LayTheoIdAsync(int id) => _duLieu.ThuongHieus
        .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);

    public async Task<string?> LuuAsync(ThuongHieuChinhSuaViewModel duLieu)
    {
        var duongDan = DuongDanHelper.Tao(string.IsNullOrWhiteSpace(duLieu.DuongDan) ? duLieu.TenThuongHieu : duLieu.DuongDan);
        if (string.IsNullOrWhiteSpace(duongDan)) return "Đường dẫn không hợp lệ.";

        var trungDuongDan = await _duLieu.ThuongHieus.AnyAsync(x => x.DuongDan == duongDan && x.Id != duLieu.Id);
        if (trungDuongDan) return "Đường dẫn đã tồn tại. Hãy nhập tên hoặc đường dẫn khác.";

        var thuongHieu = duLieu.Id == 0 ? new ThuongHieu { NgayTao = DateTime.UtcNow } :
            await _duLieu.ThuongHieus.FirstOrDefaultAsync(x => x.Id == duLieu.Id && !x.DaXoa);
        if (thuongHieu is null) return "Không tìm thấy thương hiệu.";

        thuongHieu.TenThuongHieu = duLieu.TenThuongHieu.Trim();
        thuongHieu.DuongDan = duongDan;
        thuongHieu.Logo = duLieu.Logo?.Trim();
        thuongHieu.MoTa = duLieu.MoTa?.Trim();
        thuongHieu.QuocGia = duLieu.QuocGia?.Trim();
        thuongHieu.HienThi = duLieu.HienThi;
        if (duLieu.Id == 0) _duLieu.ThuongHieus.Add(thuongHieu);
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> DoiTrangThaiHienThiAsync(int id)
    {
        var thuongHieu = await _duLieu.ThuongHieus.FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (thuongHieu is null) return "Không tìm thấy thương hiệu.";
        thuongHieu.HienThi = !thuongHieu.HienThi;
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> XoaMemAsync(int id)
    {
        var thuongHieu = await _duLieu.ThuongHieus.Include(x => x.SanPhams).FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (thuongHieu is null) return "Không tìm thấy thương hiệu.";
        if (thuongHieu.SanPhams.Any(x => !x.DaXoa)) return "Không thể xóa thương hiệu đang có sản phẩm.";
        thuongHieu.DaXoa = true;
        thuongHieu.HienThi = false;
        await _duLieu.SaveChangesAsync();
        return null;
    }
}
