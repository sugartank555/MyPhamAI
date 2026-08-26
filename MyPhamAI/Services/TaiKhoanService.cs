using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class TaiKhoanService : ITaiKhoanService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly IPasswordHasher<NguoiDung> _maHoaMatKhau;

    public TaiKhoanService(
        ApplicationDbContext duLieu,
        IPasswordHasher<NguoiDung> maHoaMatKhau)
    {
        _duLieu = duLieu;
        _maHoaMatKhau = maHoaMatKhau;
    }

    public Task<NguoiDung?> TimTheoTaiKhoanAsync(string taiKhoan)
    {
        var giaTri = taiKhoan.Trim().ToLower();
        return _duLieu.NguoiDungs.FirstOrDefaultAsync(x =>
            x.TenDangNhap.ToLower() == giaTri || x.Email.ToLower() == giaTri);
    }

    public async Task<(bool ThanhCong, string? Loi)> DangKyAsync(DangKyViewModel duLieu)
    {
        var tenDangNhap = duLieu.TenDangNhap.Trim();
        var email = duLieu.Email.Trim().ToLowerInvariant();

        var daTonTai = await _duLieu.NguoiDungs.AnyAsync(x =>
            x.TenDangNhap == tenDangNhap || x.Email == email);

        if (daTonTai)
        {
            return (false, "Tên đăng nhập hoặc email đã được sử dụng.");
        }

        var nguoiDung = new NguoiDung
        {
            TenDangNhap = tenDangNhap,
            Email = email,
            HoTen = duLieu.HoTen?.Trim(),
            SoDienThoai = duLieu.SoDienThoai?.Trim(),
            VaiTro = "KhachHang",
            DangHoatDong = true,
            NgayTao = DateTime.UtcNow
        };

        nguoiDung.MatKhauMaHoa = _maHoaMatKhau.HashPassword(nguoiDung, duLieu.MatKhau);
        _duLieu.NguoiDungs.Add(nguoiDung);
        await _duLieu.SaveChangesAsync();

        return (true, null);
    }
}
