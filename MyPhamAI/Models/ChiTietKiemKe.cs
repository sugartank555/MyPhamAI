namespace MyPhamAI.Models
{
    public class ChiTietKiemKe
    {
        public int Id { get; set; }

        public int PhieuKiemKeId { get; set; }

        public int SanPhamId { get; set; }

        public int? LoSanPhamId { get; set; }

        public int SoLuongHeThong { get; set; }

        public int SoLuongThucTe { get; set; }

        public int ChenhLech { get; set; }

        public PhieuKiemKe PhieuKiemKe { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public LoSanPham? LoSanPham { get; set; }
    }
}