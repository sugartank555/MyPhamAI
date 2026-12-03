using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IDanhMucQuanTriService
{
    Task<List<DanhMuc>> LayDanhSachAsync();
    Task<List<DanhMuc>> LayCongKhaiAsync();
    Task<DanhMuc?> LayTheoIdAsync(int id);
    Task<string?> LuuAsync(DanhMucChinhSuaViewModel duLieu);
    Task<string?> DoiTrangThaiHienThiAsync(int id);
    Task<string?> XoaMemAsync(int id);
}
