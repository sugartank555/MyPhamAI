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
    private readonly IWebHostEnvironment _moiTruong;

    public DanhMucQuanTriService(ApplicationDbContext duLieu, IWebHostEnvironment moiTruong)
    {
        _duLieu = duLieu;
        _moiTruong = moiTruong;
    }

    public Task<List<DanhMuc>> LayDanhSachAsync() => _duLieu.DanhMucs
        .Where(x => !x.DaXoa).OrderBy(x => x.TenDanhMuc).AsNoTracking().ToListAsync();

    public Task<List<DanhMuc>> LayCongKhaiAsync() => _duLieu.DanhMucs
        .Where(x => !x.DaXoa && x.HienThi)
        .OrderBy(x => x.TenDanhMuc)
        .AsNoTracking()
        .ToListAsync();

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

        if (duLieu.Id == 0 && duLieu.TepAnh is null) return "Hãy chọn ảnh đại diện cho danh mục.";

        var anhCu = danhMuc.HinhAnh;
        string? anhMoi = null;
        if (duLieu.TepAnh is not null)
        {
            var ketQuaAnh = await LuuAnhAsync(duLieu.TepAnh);
            if (ketQuaAnh.Loi is not null) return ketQuaAnh.Loi;
            anhMoi = ketQuaAnh.DuongDan;
            danhMuc.HinhAnh = anhMoi;
        }

        danhMuc.TenDanhMuc = duLieu.TenDanhMuc.Trim();
        danhMuc.DuongDan = duongDan;
        danhMuc.MoTa = duLieu.MoTa?.Trim();
        danhMuc.HienThi = duLieu.HienThi;
        if (duLieu.Id == 0) _duLieu.DanhMucs.Add(danhMuc);
        try
        {
            await _duLieu.SaveChangesAsync();
        }
        catch
        {
            if (anhMoi is not null) XoaAnhNoiBo(anhMoi);
            throw;
        }

        if (anhMoi is not null && !string.IsNullOrWhiteSpace(anhCu)) XoaAnhNoiBo(anhCu);
        return null;
    }

    private async Task<(string? DuongDan, string? Loi)> LuuAnhAsync(IFormFile tepAnh)
    {
        const long dungLuongToiDa = 5 * 1024 * 1024;
        if (tepAnh.Length == 0 || tepAnh.Length > dungLuongToiDa)
            return (null, "Ảnh danh mục phải có dung lượng từ 1 byte đến 5 MB.");

        var phanMoRong = Path.GetExtension(tepAnh.FileName).ToLowerInvariant();
        if (phanMoRong is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            return (null, "Ảnh danh mục chỉ nhận định dạng JPG, PNG hoặc WEBP.");

        if (!await CoChuKyAnhHopLeAsync(tepAnh, phanMoRong))
            return (null, "Tệp được chọn không phải là hình ảnh hợp lệ.");

        var thuMuc = Path.Combine(_moiTruong.WebRootPath, "uploads", "danh-muc");
        Directory.CreateDirectory(thuMuc);
        var tenTep = $"{Guid.NewGuid():N}{phanMoRong}";
        await using var tepDich = new FileStream(
            Path.Combine(thuMuc, tenTep), FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await tepAnh.CopyToAsync(tepDich);
        return ($"/uploads/danh-muc/{tenTep}", null);
    }

    private static async Task<bool> CoChuKyAnhHopLeAsync(IFormFile tepAnh, string phanMoRong)
    {
        var dauTep = new byte[12];
        await using var luong = tepAnh.OpenReadStream();
        var daDoc = await luong.ReadAsync(dauTep.AsMemory(0, dauTep.Length));

        return phanMoRong switch
        {
            ".jpg" or ".jpeg" => daDoc >= 3 && dauTep[0] == 0xFF && dauTep[1] == 0xD8 && dauTep[2] == 0xFF,
            ".png" => daDoc >= 8 && dauTep.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => daDoc >= 12 && dauTep.AsSpan(0, 4).SequenceEqual("RIFF"u8) && dauTep.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private void XoaAnhNoiBo(string duongDan)
    {
        const string thuMucCongKhai = "/uploads/danh-muc/";
        if (!duongDan.StartsWith(thuMucCongKhai, StringComparison.OrdinalIgnoreCase)) return;

        var thuMuc = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, "uploads", "danh-muc"));
        var tep = Path.GetFullPath(Path.Combine(thuMuc, Path.GetFileName(duongDan)));
        if (tep.StartsWith(thuMuc + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(tep))
            File.Delete(tep);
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
