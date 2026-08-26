using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface ITaiKhoanService
{
    Task<NguoiDung?> TimTheoTaiKhoanAsync(string taiKhoan);

    Task<(bool ThanhCong, string? Loi)> DangKyAsync(DangKyViewModel duLieu);
}
