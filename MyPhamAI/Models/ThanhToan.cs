using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class ThanhToan
    {
        public int Id { get; set; }

        public int DonHangId { get; set; }

        [Required]
        [MaxLength(50)]
        public string NhaCungCap { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? MaGiaoDich { get; set; }

        [Precision(18, 2)]
        public decimal SoTien { get; set; }

        [Required]
        [MaxLength(30)]
        public string TrangThai { get; set; } = "ChoThanhToan";

        [MaxLength(50)]
        public string? PhuongThuc { get; set; }

        [MaxLength(1000)]
        public string? DuongDanThanhToan { get; set; }

        public DateTime? NgayThanhToan { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DonHang DonHang { get; set; } = null!;
    }
}