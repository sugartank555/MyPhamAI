using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IPhieuNhapQuanTriService
{
    Task<List<PhieuNhap>> LayDanhSachAsync(); Task<List<NhaCungCap>> LayNhaCungCapsAsync(); Task<List<Kho>> LayKhosAsync(); Task<List<SanPham>> LaySanPhamsAsync(); Task<string?> TaoAsync(PhieuNhapTaoViewModel duLieu,int nguoiThucHienId);
}
