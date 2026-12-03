using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IBannerService{Task<List<Banner>> LayDanhSachAsync();Task<List<Banner>> LayCongKhaiAsync();Task<Banner?> LayAsync(int id);Task<string?> LuuAsync(BannerChinhSuaViewModel duLieu);Task<string?> XoaAsync(int id);}
