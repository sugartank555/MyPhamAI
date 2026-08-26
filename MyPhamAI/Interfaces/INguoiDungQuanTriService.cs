using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface INguoiDungQuanTriService{Task<List<NguoiDungQuanTriViewModel>> LayDanhSachAsync(string? timKiem);Task<string?> DoiTrangThaiAsync(int id);Task<string?> DoiVaiTroAsync(int id,string vaiTro);}
