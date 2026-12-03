using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IMaGiamGiaQuanTriService{Task<List<MaGiamGia>> LayDanhSachAsync();Task<MaGiamGia?> LayAsync(int id);Task<string?> LuuAsync(MaGiamGiaChinhSuaViewModel duLieu);Task<string?> DoiTrangThaiAsync(int id);}
