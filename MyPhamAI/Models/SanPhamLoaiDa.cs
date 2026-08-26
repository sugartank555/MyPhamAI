namespace MyPhamAI.Models
{
    public class SanPhamLoaiDa
    {
        public int SanPhamId { get; set; }

        public int LoaiDaId { get; set; }

        public SanPham SanPham { get; set; } = null!;

        public LoaiDa LoaiDa { get; set; } = null!;
    }
}