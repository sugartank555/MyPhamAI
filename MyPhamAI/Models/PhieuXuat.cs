using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class PhieuXuat
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaPhieuXuat { get; set; } = string.Empty;

        public int KhoId { get; set; }

        public int NhanVienId { get; set; }

        public int? DonHangId { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "ChoXacNhan";

        [MaxLength(1000)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayXacNhan { get; set; }

        public Kho Kho { get; set; } = null!;

        public NguoiDung NhanVien { get; set; } = null!;

        public DonHang? DonHang { get; set; }

        public ICollection<ChiTietPhieuXuat> ChiTietPhieuXuats { get; set; }
            = new List<ChiTietPhieuXuat>();
    }
}