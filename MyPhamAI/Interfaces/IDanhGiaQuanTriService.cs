using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDanhGiaQuanTriService{Task<List<DanhGiaQuanTriViewModel>> LayAsync();Task<string?> DoiTrangThaiAsync(int id);}
