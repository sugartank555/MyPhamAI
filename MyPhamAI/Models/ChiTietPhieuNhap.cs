using Microsoft.EntityFrameworkCore;

namespace MyPhamAI.Models
{
    public class ChiTietPhieuNhap
    {
        public int Id { get; set; }

        public int PhieuNhapId { get; set; }

        public int SanPhamId { get; set; }

        public int LoSanPhamId { get; set; }

        public int SoLuong { get; set; }

        [Precision(18, 2)]
        public decimal DonGiaNhap { get; set; }

        [Precision(18, 2)]
        public decimal ThanhTien { get; set; }

        public PhieuNhap PhieuNhap { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public LoSanPham LoSanPham { get; set; } = null!;
    }
}