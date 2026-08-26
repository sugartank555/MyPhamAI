using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class Kho
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaKho { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string TenKho { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DiaChi { get; set; }

        public bool DangHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public ICollection<TonKho> TonKhos { get; set; }
            = new List<TonKho>();
    }
}