using Microsoft.AspNetCore.Http;
using MyPhamAI.Models;

namespace MyPhamAI.Interfaces;

public interface IHinhAnhSanPhamQuanTriService
{
    Task<SanPham?> LaySanPhamAsync(int sanPhamId);
    Task<List<HinhAnhSanPham>> LayDanhSachAsync(int sanPhamId);
    Task<string?> TaiLenNhieuAsync(int sanPhamId, IReadOnlyCollection<IFormFile> tepAnhs);
    Task<string?> ChonAnhChinhAsync(int id);
    Task<string?> XoaAsync(int id);
}
