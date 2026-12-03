namespace MyPhamAI.ViewModels;

public class DonHangQuanTriViewModel
{
    public int Id { get; set; }
    public string MaDonHang { get; set; } = string.Empty;
    public string KhachHang { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChiGiaoHang { get; set; } = string.Empty;
    public decimal TamTinh { get; set; }
    public decimal TienGiam { get; set; }
    public decimal PhiVanChuyen { get; set; }
    public decimal TongTien { get; set; }
    public string PhuongThucThanhToan { get; set; } = string.Empty;
    public string TrangThaiDonHang { get; set; } = string.Empty;
    public string TrangThaiThanhToan { get; set; } = string.Empty;
    public string? MaGiaoDich { get; set; }
    public DateTime? NgayThanhToan { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public string? GhiChu { get; set; }
    public int TongSoLuong { get; set; }
    public List<ChiTietDonHangQuanTriViewModel> ChiTiets { get; set; } = [];
    public List<ThanhToanDonHangViewModel> ThanhToans { get; set; } = [];
}

public class ChiTietDonHangQuanTriViewModel
{
    public string TenSanPham { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}

public class ThanhToanDonHangViewModel
{
    public int Id { get; set; }
    public string NhaCungCap { get; set; } = string.Empty;
    public string? MaGiaoDich { get; set; }
    public decimal SoTien { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? PhuongThuc { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? NgayThanhToan { get; set; }
}
