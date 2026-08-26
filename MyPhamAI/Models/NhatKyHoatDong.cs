using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class NhatKyHoatDong
    {
        public long Id { get; set; }

        public int? NguoiDungId { get; set; }

        [Required]
        [MaxLength(100)]
        public string HanhDong { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? DoiTuong { get; set; }

        [MaxLength(100)]
        public string? MaDoiTuong { get; set; }

        [MaxLength(2000)]
        public string? NoiDung { get; set; }

        [MaxLength(100)]
        public string? DiaChiIp { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public NguoiDung? NguoiDung { get; set; }
    }
}