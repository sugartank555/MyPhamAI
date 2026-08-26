namespace MyPhamAI.Models
{
    public class ChiTietPhieuXuat
    {
        public int Id { get; set; }

        public int PhieuXuatId { get; set; }

        public int SanPhamId { get; set; }

        public int LoSanPhamId { get; set; }

        public int SoLuong { get; set; }

        public PhieuXuat PhieuXuat { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public LoSanPham LoSanPham { get; set; } = null!;
    }
}