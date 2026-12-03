using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IThongBaoQuanTriService
{
    Task<ThongBaoQuanTriViewModel> LayAsync(bool laQuanTriVien);
}
