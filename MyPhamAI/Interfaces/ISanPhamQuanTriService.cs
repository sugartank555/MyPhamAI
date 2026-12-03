using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface ISanPhamQuanTriService
{
    Task<List<SanPham>> LayDanhSachAsync(string? tuKhoa);
    Task<SanPham?> LayTheoIdAsync(int id);
    Task<List<DanhMuc>> LayDanhMucsAsync();
    Task<List<ThuongHieu>> LayThuongHieusAsync();
    Task<List<LoaiDa>> LayLoaiDasAsync();
    Task<List<CongDung>> LayCongDungsAsync();
    Task<List<ThanhPhan>> LayThanhPhansAsync();
    Task<string?> LuuAsync(SanPhamChinhSuaViewModel duLieu);
    Task<string?> XoaMemAsync(int id);
}
