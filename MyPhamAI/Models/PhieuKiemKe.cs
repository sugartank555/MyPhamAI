using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class PhieuKiemKe
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaPhieuKiemKe { get; set; } = string.Empty;

        public int KhoId { get; set; }

        public int NhanVienId { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "ChoXacNhan";

        [MaxLength(1000)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayXacNhan { get; set; }

        public Kho Kho { get; set; } = null!;

        public NguoiDung NhanVien { get; set; } = null!;

        public ICollection<ChiTietKiemKe> ChiTietKiemKes { get; set; }
            = new List<ChiTietKiemKe>();
    }
}