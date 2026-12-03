using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ISanPhamCongKhaiService
{
    Task<SanPhamCongKhaiViewModel> LayDanhSachAsync(string? tuKhoa,int? danhMucId,int? thuongHieuId,int? loaiDaId,int? congDungId,decimal? giaTu,decimal? giaDen,string? sapXep,int trang,string? cauHoiAI=null);
    Task<DuLieuTimKiemAIViewModel> LayDuLieuTimKiemAIAsync();
    Task<SanPham?> LayChiTietAsync(string duongDan);
}
