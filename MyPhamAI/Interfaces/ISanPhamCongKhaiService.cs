using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ISanPhamCongKhaiService{Task<SanPhamCongKhaiViewModel> LayDanhSachAsync(string? tuKhoa,int? danhMucId,int? thuongHieuId);Task<SanPham?> LayChiTietAsync(string duongDan);}
