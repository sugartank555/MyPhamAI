using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class Banner
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string TieuDe { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string HinhAnh { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DuongDanLienKet { get; set; }

        public int ThuTu { get; set; }

        public bool HienThi { get; set; } = true;

        public DateTime? NgayBatDau { get; set; }

        public DateTime? NgayKetThuc { get; set; }
    }
}