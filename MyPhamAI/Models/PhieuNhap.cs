using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class PhieuNhap
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaPhieuNhap { get; set; } = string.Empty;

        public int NhaCungCapId { get; set; }

        public int KhoId { get; set; }

        public int NhanVienId { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "ChoXacNhan";

        [Precision(18, 2)]
        public decimal TongTien { get; set; }

        [MaxLength(1000)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayXacNhan { get; set; }

        public NhaCungCap NhaCungCap { get; set; } = null!;

        public Kho Kho { get; set; } = null!;

        public NguoiDung NhanVien { get; set; } = null!;

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
            = new List<ChiTietPhieuNhap>();
    }
}