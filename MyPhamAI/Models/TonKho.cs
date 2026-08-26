namespace MyPhamAI.Models
{
    public class TonKho
    {
        public int Id { get; set; }

        public int KhoId { get; set; }

        public int LoSanPhamId { get; set; }

        public int SoLuong { get; set; }

        public DateTime NgayCapNhat { get; set; } = DateTime.UtcNow;

        public Kho Kho { get; set; } = null!;

        public LoSanPham LoSanPham { get; set; } = null!;
    }
}