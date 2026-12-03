namespace MyPhamAI.ViewModels;

public class DonHangCuaToiViewModel
{
    public int Id { get; set; }
    public string MaDonHang { get; set; } = string.Empty;
    public DateTime NgayTao { get; set; }
    public decimal TongTien { get; set; }
    public string PhuongThucThanhToan { get; set; } = string.Empty;
    public string TrangThaiDonHang { get; set; } = string.Empty;
    public string TrangThaiThanhToan { get; set; } = string.Empty;
    public string? MaGiaoDich { get; set; }
    public DateTime? NgayThanhToan { get; set; }
    public int TongSoLuong { get; set; }
}

public class DonHangCuaToiChiTietViewModel : DonHangCuaToiViewModel
{
    public string HoTenNguoiNhan { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChiGiaoHang { get; set; } = string.Empty;
    public decimal TamTinh { get; set; }
    public decimal TienGiam { get; set; }
    public decimal PhiVanChuyen { get; set; }
    public string? GhiChu { get; set; }
    public List<ChiTietDonHangCuaToiViewModel> ChiTiets { get; set; } = [];
    public List<ThanhToanDonHangViewModel> ThanhToans { get; set; } = [];
}

public class ChiTietDonHangCuaToiViewModel
{
    public string TenSanPham { get; set; } = string.Empty;
    public string DuongDan { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}
