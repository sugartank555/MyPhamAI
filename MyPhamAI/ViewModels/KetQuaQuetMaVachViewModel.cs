namespace MyPhamAI.ViewModels;
public class KetQuaQuetMaVachViewModel
{
    public int Id { get; set; }
    public string MaSanPham { get; set; } = string.Empty;
    public string MaVach { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string TenThuongHieu { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? AnhChinh { get; set; }
}
