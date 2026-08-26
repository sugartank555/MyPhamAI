using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IThuongHieuQuanTriService
{
    Task<List<ThuongHieu>> LayDanhSachAsync();
    Task<ThuongHieu?> LayTheoIdAsync(int id);
    Task<string?> LuuAsync(ThuongHieuChinhSuaViewModel duLieu);
    Task<string?> DoiTrangThaiHienThiAsync(int id);
    Task<string?> XoaMemAsync(int id);
}
