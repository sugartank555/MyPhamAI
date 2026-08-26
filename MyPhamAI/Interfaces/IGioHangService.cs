using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IGioHangService{Task<GioHangViewModel> LayAsync(int nguoiDungId);Task<string?> ThemAsync(int nguoiDungId,int sanPhamId,int soLuong);Task<string?> CapNhatAsync(int nguoiDungId,int chiTietId,int soLuong);Task<string?> XoaAsync(int nguoiDungId,int chiTietId);}
