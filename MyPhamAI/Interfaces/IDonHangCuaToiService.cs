using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDonHangCuaToiService{Task<List<DonHangCuaToiViewModel>> LayAsync(int nguoiDungId);Task<DonHangCuaToiChiTietViewModel?> LayChiTietAsync(int nguoiDungId,int donHangId);Task<string?> HuyAsync(int nguoiDungId,int donHangId);}
