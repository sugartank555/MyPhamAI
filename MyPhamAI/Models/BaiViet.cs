using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class BaiViet
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string TieuDe { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string DuongDan { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? AnhDaiDien { get; set; }

        [Required]
        public string NoiDung { get; set; } = string.Empty;

        public int TacGiaId { get; set; }

        public bool HienThi { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public NguoiDung TacGia { get; set; } = null!;
    }
}