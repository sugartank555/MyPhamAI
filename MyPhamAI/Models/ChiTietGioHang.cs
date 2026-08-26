using Microsoft.EntityFrameworkCore;

namespace MyPhamAI.Models
{
    public class ChiTietGioHang
    {
        public int Id { get; set; }

        public int GioHangId { get; set; }

        public int SanPhamId { get; set; }

        public int SoLuong { get; set; }

        [Precision(18, 2)]
        public decimal DonGia { get; set; }

        public GioHang GioHang { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;
    }
}