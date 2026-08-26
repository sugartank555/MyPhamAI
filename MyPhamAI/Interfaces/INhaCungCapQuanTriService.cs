using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface INhaCungCapQuanTriService { Task<List<NhaCungCap>> LayDanhSachAsync(); Task<NhaCungCap?> LayTheoIdAsync(int id); Task<string?> LuuAsync(NhaCungCapChinhSuaViewModel duLieu); Task<string?> DoiTrangThaiAsync(int id); }
