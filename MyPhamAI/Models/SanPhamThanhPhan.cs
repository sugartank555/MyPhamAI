namespace MyPhamAI.Models;

public class SanPhamThanhPhan
{
    public int SanPhamId { get; set; }
    public int ThanhPhanId { get; set; }

    public SanPham SanPham { get; set; } = null!;
    public ThanhPhan ThanhPhan { get; set; } = null!;
}
