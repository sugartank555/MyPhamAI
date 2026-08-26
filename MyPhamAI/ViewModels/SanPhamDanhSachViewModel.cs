namespace MyPhamAI.ViewModels;
public class SanPhamDanhSachViewModel
{
    public int Id { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public string DuongDan { get; set; } = string.Empty;
    public string TenThuongHieu { get; set; } = string.Empty;
    public string TenDanhMuc { get; set; } = string.Empty;
    public decimal GiaBan { get; set; }
    public decimal? GiaKhuyenMai { get; set; }
    public string? AnhChinh { get; set; }
}
