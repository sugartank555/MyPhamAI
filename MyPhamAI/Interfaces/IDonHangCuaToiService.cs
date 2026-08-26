using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDonHangCuaToiService{Task<List<DonHangCuaToiViewModel>> LayAsync(int nguoiDungId);}
