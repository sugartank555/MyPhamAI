namespace MyPhamAI.ViewModels;

public sealed class ThongBaoQuanTriViewModel
{
    public int ChatDangCho { get; init; }
    public int DonChoXacNhan { get; init; }
    public int ThanhToanDangCho { get; init; }
    public int PhieuNhapDangCho { get; init; }
    public int PhieuXuatDangCho { get; init; }
    public int KiemKeDangCho { get; init; }
    public int Tong => ChatDangCho + DonChoXacNhan + ThanhToanDangCho
        + PhieuNhapDangCho + PhieuXuatDangCho + KiemKeDangCho;
}
