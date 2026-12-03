using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface ILiveChatService
{
    Task<LiveChatCuocTroChuyenViewModel> TaoHoacLayAsync(int khachHangId, string noiDung);
    Task<LiveChatCuocTroChuyenViewModel?> LayChoNguoiDungAsync(int cuocTroChuyenId, int nguoiDungId, bool laNhanVien);
    Task<LiveChatCuocTroChuyenViewModel?> LayHienTaiCuaKhachAsync(int khachHangId);
    Task<LiveChatNhanVienViewModel> LayDanhSachNhanVienAsync(int nhanVienId);
    Task<LiveChatCuocTroChuyenViewModel?> NhanTuVanAsync(int cuocTroChuyenId, int nhanVienId);
    Task<LiveChatTinNhanViewModel> GuiTinNhanAsync(int cuocTroChuyenId, int nguoiGuiId, bool laNhanVien, string noiDung);
    Task<LiveChatGuiAnhKetQua> GuiAnhAsync(int? cuocTroChuyenId, int nguoiGuiId, bool laNhanVien, IFormFile anhGoc, IFormFile anhThuNho);
    Task<bool> KetThucAsync(int cuocTroChuyenId, int nhanVienId);
    Task<LiveChatQuanTriViewModel> LayQuanTriAsync();
    Task<LiveChatCuocTroChuyenViewModel?> LayChiTietQuanTriAsync(int cuocTroChuyenId);
    Task<bool> XoaQuanTriAsync(int cuocTroChuyenId);
}
