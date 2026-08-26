using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IPhieuKiemKeQuanTriService{Task<List<PhieuKiemKe>> LayDanhSachAsync();Task<List<LuaChonTonKhoViewModel>> LayLuaChonTonKhoAsync();Task<string?> TaoAsync(PhieuKiemKeTaoViewModel duLieu,int nguoiThucHienId);}
