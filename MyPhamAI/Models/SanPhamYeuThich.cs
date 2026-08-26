namespace MyPhamAI.Models
{
    public class SanPhamYeuThich
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        public int SanPhamId { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public NguoiDung NguoiDung { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;
    }
}