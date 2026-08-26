using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IPhieuXuatQuanTriService{Task<List<PhieuXuat>> LayDanhSachAsync();Task<List<Kho>> LayKhosAsync();Task<List<SanPham>> LaySanPhamsCoTonAsync(int? khoId);Task<string?> TaoAsync(PhieuXuatTaoViewModel duLieu,int nguoiThucHienId);}
