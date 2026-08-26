using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class ThuongHieu
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenThuongHieu { get; set; } = string.Empty;

        [Required]
        [MaxLength(180)]
        public string DuongDan { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Logo { get; set; }

        [MaxLength(1000)]
        public string? MoTa { get; set; }

        [MaxLength(100)]
        public string? QuocGia { get; set; }

        public bool HienThi { get; set; } = true;

        public bool DaXoa { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public ICollection<SanPham> SanPhams { get; set; }
            = new List<SanPham>();
    }
}