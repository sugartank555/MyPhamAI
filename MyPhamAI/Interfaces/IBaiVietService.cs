using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IBaiVietService{Task<List<BaiViet>> LayQuanTriAsync();Task<List<BaiViet>> LayCongKhaiAsync();Task<List<BaiViet>> LayCongKhaiMoiNhatAsync(int soLuong);Task<BaiViet?> LayAsync(int id);Task<BaiViet?> LayCongKhaiTheoDuongDanAsync(string duongDan);Task<string?> LuuAsync(int tacGiaId,BaiVietChinhSuaViewModel duLieu);Task<string?> XoaAsync(int id);}
