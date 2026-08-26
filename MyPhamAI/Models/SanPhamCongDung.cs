namespace MyPhamAI.Models
{
    public class SanPhamCongDung
    {
        public int SanPhamId { get; set; }

        public int CongDungId { get; set; }

        public SanPham SanPham { get; set; } = null!;

        public CongDung CongDung { get; set; } = null!;
    }
}