using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDonHangQuanTriService{Task<List<DonHangQuanTriViewModel>> LayDanhSachAsync(string? timKiem,string? trangThai);Task<DonHangQuanTriViewModel?> LayAsync(int id);Task<string?> CapNhatTrangThaiAsync(int id,string trangThai);}
