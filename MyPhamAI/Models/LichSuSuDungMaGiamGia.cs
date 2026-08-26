namespace MyPhamAI.Models
{
    public class LichSuSuDungMaGiamGia
    {
        public int Id { get; set; }

        public int MaGiamGiaId { get; set; }

        public int NguoiDungId { get; set; }

        public int DonHangId { get; set; }

        public DateTime NgaySuDung { get; set; } = DateTime.UtcNow;

        public MaGiamGia MaGiamGia { get; set; } = null!;

        public NguoiDung NguoiDung { get; set; } = null!;

        public DonHang DonHang { get; set; } = null!;
    }
}