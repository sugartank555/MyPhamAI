using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;

namespace MyPhamAI.Services;

public class HinhAnhSanPhamQuanTriService : IHinhAnhSanPhamQuanTriService
{
    private static readonly string[] PhanMoRongHopLe = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly ApplicationDbContext _duLieu;
    private readonly IWebHostEnvironment _moiTruong;

    public HinhAnhSanPhamQuanTriService(ApplicationDbContext duLieu, IWebHostEnvironment moiTruong)
    {
        _duLieu = duLieu;
        _moiTruong = moiTruong;
    }

    public Task<SanPham?> LaySanPhamAsync(int sanPhamId) => _duLieu.SanPhams.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sanPhamId && !x.DaXoa);
    public Task<List<HinhAnhSanPham>> LayDanhSachAsync(int sanPhamId) => _duLieu.HinhAnhSanPhams.Where(x => x.SanPhamId == sanPhamId).OrderByDescending(x => x.LaAnhChinh).ThenBy(x => x.ThuTu).AsNoTracking().ToListAsync();

    public async Task<string?> TaiLenNhieuAsync(int sanPhamId, IReadOnlyCollection<IFormFile> tepAnhs)
    {
        if (!await _duLieu.SanPhams.AnyAsync(x => x.Id == sanPhamId && !x.DaXoa)) return "Không tìm thấy sản phẩm.";
        if (tepAnhs.Count == 0) return "Vui lòng chọn ít nhất một ảnh.";
        if (tepAnhs.Count > 10) return "Mỗi lần chỉ được tải tối đa 10 ảnh.";

        foreach (var tepAnh in tepAnhs)
        {
            var phanMoRong = Path.GetExtension(tepAnh.FileName).ToLowerInvariant();
            if (tepAnh.Length == 0 || tepAnh.Length > 5 * 1024 * 1024) return $"Ảnh '{tepAnh.FileName}' phải có dung lượng từ 1 byte đến 5 MB.";
            if (!PhanMoRongHopLe.Contains(phanMoRong) || !tepAnh.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)) return $"Tệp '{tepAnh.FileName}' không phải ảnh JPG, PNG hoặc WEBP.";
        }

        var thuMuc = Path.Combine(_moiTruong.WebRootPath, "uploads", "san-pham");
        Directory.CreateDirectory(thuMuc);
        var chuaCoAnh = !await _duLieu.HinhAnhSanPhams.AnyAsync(x => x.SanPhamId == sanPhamId);
        var thuTuBatDau = await _duLieu.HinhAnhSanPhams.Where(x => x.SanPhamId == sanPhamId).Select(x => (int?)x.ThuTu).MaxAsync() ?? -1;

        foreach (var tepAnh in tepAnhs)
        {
            var phanMoRong = Path.GetExtension(tepAnh.FileName).ToLowerInvariant();
            var tenTep = $"{Guid.NewGuid():N}{phanMoRong}";
            await using var luong = File.Create(Path.Combine(thuMuc, tenTep));
            await tepAnh.CopyToAsync(luong);
            _duLieu.HinhAnhSanPhams.Add(new HinhAnhSanPham { SanPhamId = sanPhamId, DuongDan = $"/uploads/san-pham/{tenTep}", LaAnhChinh = chuaCoAnh, ThuTu = ++thuTuBatDau });
            chuaCoAnh = false;
        }
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> ChonAnhChinhAsync(int id)
    {
        var anh = await _duLieu.HinhAnhSanPhams.FindAsync(id);
        if (anh is null) return "Không tìm thấy ảnh.";
        var danhSach = await _duLieu.HinhAnhSanPhams.Where(x => x.SanPhamId == anh.SanPhamId).ToListAsync();
        foreach (var item in danhSach) item.LaAnhChinh = item.Id == id;
        await _duLieu.SaveChangesAsync();
        return null;
    }

    public async Task<string?> XoaAsync(int id)
    {
        var anh = await _duLieu.HinhAnhSanPhams.FindAsync(id);
        if (anh is null) return "Không tìm thấy ảnh.";
        var sanPhamId = anh.SanPhamId;
        var duongDanVatLy = Path.Combine(_moiTruong.WebRootPath, anh.DuongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        _duLieu.HinhAnhSanPhams.Remove(anh);
        await _duLieu.SaveChangesAsync();
        if (File.Exists(duongDanVatLy)) File.Delete(duongDanVatLy);
        if (anh.LaAnhChinh)
        {
            var anhThayThe = await _duLieu.HinhAnhSanPhams.Where(x => x.SanPhamId == sanPhamId).OrderBy(x => x.Id).FirstOrDefaultAsync();
            if (anhThayThe is not null) { anhThayThe.LaAnhChinh = true; await _duLieu.SaveChangesAsync(); }
        }
        return null;
    }
}
