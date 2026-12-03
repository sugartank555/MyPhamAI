using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IDonHangQuanTriService
{
    Task<List<DonHangQuanTriViewModel>> LayDanhSachAsync(
        string? timKiem,
        string? trangThaiDonHang,
        string? phuongThucThanhToan = null,
        string? trangThaiThanhToan = null);
    Task<DonHangQuanTriViewModel?> LayAsync(int id);
    Task<string?> CapNhatTrangThaiAsync(int id, string trangThai);
}
