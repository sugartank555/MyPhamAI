using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public sealed class ThongBaoQuanTriService : IThongBaoQuanTriService
{
    private readonly ApplicationDbContext _duLieu;

    public ThongBaoQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;

    public async Task<ThongBaoQuanTriViewModel> LayAsync(bool laQuanTriVien)
    {
        var chat = await _duLieu.CuocTroChuyens.AsNoTracking()
            .CountAsync(x => x.Loai == "HoTroTrucTuyen" && x.TrangThai == "Waiting");
        var donHang = await _duLieu.DonHangs.AsNoTracking()
            .CountAsync(x => x.TrangThaiDonHang == "ChoXacNhan");
        var thanhToan = laQuanTriVien
            ? await _duLieu.ThanhToans.AsNoTracking().CountAsync(x => x.TrangThai == "ChoThanhToan")
            : 0;
        var phieuNhap = await _duLieu.PhieuNhaps.AsNoTracking()
            .CountAsync(x => x.TrangThai == "ChoXacNhan");
        var phieuXuat = await _duLieu.PhieuXuats.AsNoTracking()
            .CountAsync(x => x.TrangThai == "ChoXacNhan");
        var kiemKe = await _duLieu.PhieuKiemKes.AsNoTracking()
            .CountAsync(x => x.TrangThai == "ChoXacNhan");

        return new ThongBaoQuanTriViewModel
        {
            ChatDangCho = chat,
            DonChoXacNhan = donHang,
            ThanhToanDangCho = thanhToan,
            PhieuNhapDangCho = phieuNhap,
            PhieuXuatDangCho = phieuXuat,
            KiemKeDangCho = kiemKe
        };
    }
}
