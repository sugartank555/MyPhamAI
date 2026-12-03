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

    public Task<HoSoCaNhanViewModel?> LayHoSoAsync(int nguoiDungId) => _duLieu.NguoiDungs.Where(x => x.Id == nguoiDungId).Select(x => new HoSoCaNhanViewModel { TenDangNhap=x.TenDangNhap, Email=x.Email, HoTen=x.HoTen??string.Empty, SoDienThoai=x.SoDienThoai??string.Empty }).AsNoTracking().FirstOrDefaultAsync();

    public async Task<string?> CapNhatHoSoAsync(int nguoiDungId, HoSoCaNhanViewModel duLieu)
    {
        var nguoiDung = await _duLieu.NguoiDungs.FindAsync(nguoiDungId);
        if (nguoiDung is null) return "Không tìm thấy tài khoản.";
        nguoiDung.HoTen = duLieu.HoTen.Trim(); nguoiDung.SoDienThoai = duLieu.SoDienThoai.Trim(); nguoiDung.NgayCapNhat = DateTime.UtcNow;
        await _duLieu.SaveChangesAsync(); return null;
    }

    public async Task<string?> DoiMatKhauAsync(int nguoiDungId, DoiMatKhauViewModel duLieu)
    {
        var nguoiDung = await _duLieu.NguoiDungs.FindAsync(nguoiDungId);
        if (nguoiDung is null) return "Không tìm thấy tài khoản.";
        if (_maHoaMatKhau.VerifyHashedPassword(nguoiDung, nguoiDung.MatKhauMaHoa, duLieu.MatKhauHienTai) == PasswordVerificationResult.Failed) return "Mật khẩu hiện tại không đúng.";
        nguoiDung.MatKhauMaHoa = _maHoaMatKhau.HashPassword(nguoiDung, duLieu.MatKhauMoi); nguoiDung.NgayCapNhat = DateTime.UtcNow;
        await _duLieu.SaveChangesAsync(); return null;
    }
}
