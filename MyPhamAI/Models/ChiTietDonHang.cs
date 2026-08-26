using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class ChiTietDonHang
    {
        public int Id { get; set; }

        public int DonHangId { get; set; }

        public int SanPhamId { get; set; }

        [Required]
        [MaxLength(255)]
        public string TenSanPham { get; set; } = string.Empty;

        public int SoLuong { get; set; }

        [Precision(18, 2)]
        public decimal DonGia { get; set; }

        [Precision(18, 2)]
        public decimal ThanhTien { get; set; }

        public DonHang DonHang { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public DanhGia? DanhGia { get; set; }
    }
}