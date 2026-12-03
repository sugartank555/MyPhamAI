namespace MyPhamAI.ViewModels;

public static class LoaiCuocTroChuyen
{
    public const string TuVanAI = "TuVanAI";
    public const string HoTroTrucTuyen = "HoTroTrucTuyen";
}

public static class TrangThaiLiveChat
{
    public const string DangCho = "Waiting";
    public const string DangHoatDong = "Active";
    public const string DaDong = "Closed";
}

public sealed class LiveChatTinNhanViewModel
{
    public int Id { get; init; }
    public int CuocTroChuyenId { get; init; }
    public int? NguoiGuiId { get; init; }
    public string VaiTroNguoiGui { get; init; } = string.Empty;
    public string TenNguoiGui { get; init; } = string.Empty;
    public string NoiDung { get; init; } = string.Empty;
    public DateTime NgayTao { get; init; }
    public LiveChatAnhViewModel? Anh { get; init; }
}

public sealed class LiveChatAnhViewModel
{
    public int Id { get; init; }
    public string TenTepGoc { get; init; } = string.Empty;
    public string LoaiNoiDung { get; init; } = string.Empty;
    public long DungLuong { get; init; }
    public string DuongDanGoc { get; init; } = string.Empty;
    public string DuongDanThumbnail { get; init; } = string.Empty;
}

public sealed class LiveChatGuiAnhKetQua
{
    public LiveChatTinNhanViewModel TinNhan { get; init; } = null!;
    public LiveChatCuocTroChuyenViewModel CuocTroChuyen { get; init; } = null!;
}

public sealed class LiveChatCuocTroChuyenViewModel
{
    public int Id { get; init; }
    public int KhachHangId { get; init; }
    public int? NhanVienPhuTrachId { get; init; }
    public string TenKhachHang { get; init; } = string.Empty;
    public string? TenNhanVien { get; init; }
    public string TrangThai { get; init; } = string.Empty;
    public DateTime NgayTao { get; init; }
    public DateTime? NgayNhan { get; init; }
    public List<LiveChatTinNhanViewModel> TinNhans { get; init; } = [];
}

public sealed class LiveChatNhanVienViewModel
{
    public List<LiveChatCuocTroChuyenViewModel> DangCho { get; init; } = [];
    public List<LiveChatCuocTroChuyenViewModel> CuaToi { get; init; } = [];
}

public sealed class LiveChatQuanTriViewModel
{
    public List<LiveChatCuocTroChuyenViewModel> DangCho { get; init; } = [];
    public List<LiveChatCuocTroChuyenViewModel> DangTuVan { get; init; } = [];
    public List<LiveChatCuocTroChuyenViewModel> DaGiaiQuyet { get; init; } = [];
    public List<LiveChatCuocTroChuyenViewModel> LichSu { get; init; } = [];
}
