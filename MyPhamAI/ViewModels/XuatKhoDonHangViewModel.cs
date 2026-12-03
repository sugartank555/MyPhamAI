namespace MyPhamAI.ViewModels;

public class XuatKhoDonHangViewModel
{
    public int DonHangId { get; set; }
    public string MaDonHang { get; set; } = string.Empty;
    public string KhachHang { get; set; } = string.Empty;
    public string TrangThaiDonHang { get; set; } = string.Empty;
    public int KhoId { get; set; }
    public List<XuatKhoDonHangChiTietViewModel> ChiTiets { get; set; } = [];
    public List<KhoLuaChonXuatKhoViewModel> Khos { get; set; } = [];
}

public class XuatKhoDonHangChiTietViewModel
{
    public int SanPhamId { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public string? MaVach { get; set; }
    public int SoLuongCanXuat { get; set; }
}

public class KhoLuaChonXuatKhoViewModel
{
    public int Id { get; set; }
    public string TenKho { get; set; } = string.Empty;
}

public class XuatKhoDonHangXacNhanViewModel
{
    public int DonHangId { get; set; }
    public int KhoId { get; set; }
    public List<XuatKhoDonHangChiTietViewModel> ChiTiets { get; set; } = [];
}
