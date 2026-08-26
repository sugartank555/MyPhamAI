namespace MyPhamAI.ViewModels;
public class TonKhoTongQuanViewModel
{
    public int TonKhoId { get; set; }
    public string TenKho { get; set; } = string.Empty;
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string SoLo { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public int MucTonToiThieu { get; set; }
    public DateTime HanSuDung { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}
