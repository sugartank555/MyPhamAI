using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDatHangService
{
    Task<DatHangViewModel> LayThongTinAsync(int nguoiDungId);
    Task<KetQuaKiemTraMaGiamGiaViewModel> KiemTraMaGiamGiaAsync(int nguoiDungId, string? maGiamGia);
    Task<(string? Loi, int? DonHangId)> TaoDonAsync(int nguoiDungId, DatHangViewModel duLieu);
    Task<DonHangHoanTatViewModel?> LayHoanTatAsync(int nguoiDungId, int donHangId);
}
