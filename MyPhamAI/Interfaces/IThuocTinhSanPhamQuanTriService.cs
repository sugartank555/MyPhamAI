using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IThuocTinhSanPhamQuanTriService
{
    Task<List<LoaiDa>> LayLoaiDasAsync();
    Task<LoaiDa?> LayLoaiDaAsync(int id);
    Task<string?> LuuLoaiDaAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu);
    Task<List<CongDung>> LayCongDungsAsync();
    Task<CongDung?> LayCongDungAsync(int id);
    Task<string?> LuuCongDungAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu);
}
