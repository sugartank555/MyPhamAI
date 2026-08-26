using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ISanPhamYeuThichService{Task<List<SanPhamDanhSachViewModel>> LayAsync(int nguoiDungId);Task<string?> ThemAsync(int nguoiDungId,int sanPhamId);Task<string?> XoaAsync(int nguoiDungId,int sanPhamId);}
