namespace MyPhamAI.ViewModels;
public class LichSuTonKhoViewModel
{
    public string TenKho { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string? SoLo { get; set; }
    public string LoaiGiaoDich { get; set; } = string.Empty;
    public int SoLuongTruoc { get; set; }
    public int SoLuongThayDoi { get; set; }
    public int SoLuongSau { get; set; }
    public string? MaChungTu { get; set; }
    public string? NguoiThucHien { get; set; }
    public DateTime NgayTao { get; set; }
}
