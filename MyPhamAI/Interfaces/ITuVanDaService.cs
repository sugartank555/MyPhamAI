using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface ITuVanDaService{Task<TuVanDaViewModel> LayAsync(int nguoiDungId);Task<TuVanDaViewModel> GuiAsync(int nguoiDungId,string cauHoi,string? loaiDa);}
