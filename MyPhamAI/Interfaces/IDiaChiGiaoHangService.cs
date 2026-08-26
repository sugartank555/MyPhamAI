using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDiaChiGiaoHangService{Task<List<DiaChiGiaoHang>> LayAsync(int nguoiDungId);Task<DiaChiGiaoHang?> LayTheoIdAsync(int nguoiDungId,int id);Task<string?> LuuAsync(int nguoiDungId,DiaChiGiaoHangChinhSuaViewModel duLieu);Task<string?> XoaAsync(int nguoiDungId,int id);}
