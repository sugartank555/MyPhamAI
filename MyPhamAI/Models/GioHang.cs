namespace MyPhamAI.Models
{
    public class GioHang
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public NguoiDung NguoiDung { get; set; } = null!;

        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
            = new List<ChiTietGioHang>();
    }
}