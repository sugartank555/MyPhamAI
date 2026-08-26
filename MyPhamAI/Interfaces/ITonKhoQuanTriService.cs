using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ITonKhoQuanTriService { Task<List<TonKhoTongQuanViewModel>> LayDanhSachAsync(string? tuKhoa); }
