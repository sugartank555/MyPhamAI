using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class NhaCungCap
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaNhaCungCap { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string TenNhaCungCap { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NguoiLienHe { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? DiaChi { get; set; }

        public bool DangHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public ICollection<LoSanPham> LoSanPhams { get; set; }
            = new List<LoSanPham>();

        public ICollection<PhieuNhap> PhieuNhaps { get; set; }
            = new List<PhieuNhap>();
    }
}