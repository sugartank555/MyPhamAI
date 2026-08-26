using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IKhoQuanTriService { Task<List<Kho>> LayDanhSachAsync(); Task<Kho?> LayTheoIdAsync(int id); Task<string?> LuuAsync(KhoChinhSuaViewModel duLieu); Task<string?> DoiTrangThaiAsync(int id); }
