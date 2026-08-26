using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ILichSuTonKhoQuanTriService{Task<List<LichSuTonKhoViewModel>> LayDanhSachAsync(string? tuKhoa);}
