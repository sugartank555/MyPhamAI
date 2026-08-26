using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class DanhMuc
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenDanhMuc { get; set; } = string.Empty;

        [Required]
        [MaxLength(180)]
        public string DuongDan { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        [MaxLength(500)]
        public string? HinhAnh { get; set; }

        public bool HienThi { get; set; } = true;

        public bool DaXoa { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public ICollection<SanPham> SanPhams { get; set; }
            = new List<SanPham>();
    }
}