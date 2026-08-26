using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class DonHang
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaDonHang { get; set; } = string.Empty;

        public int NguoiDungId { get; set; }

        public int? MaGiamGiaId { get; set; }

        [Required]
        [MaxLength(100)]
        public string HoTenNguoiNhan { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string DiaChiGiaoHang { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal TamTinh { get; set; }

        [Precision(18, 2)]
        public decimal TienGiam { get; set; }

        [Precision(18, 2)]
        public decimal PhiVanChuyen { get; set; }

        [Precision(18, 2)]
        public decimal TongTien { get; set; }

        [Required]
        [MaxLength(30)]
        public string PhuongThucThanhToan { get; set; } = "COD";

        [Required]
        [MaxLength(30)]
        public string TrangThaiThanhToan { get; set; } = "ChoThanhToan";

        [Required]
        [MaxLength(30)]
        public string TrangThaiDonHang { get; set; } = "ChoXacNhan";

        [MaxLength(1000)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public NguoiDung NguoiDung { get; set; } = null!;

        public MaGiamGia? MaGiamGia { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
            = new List<ChiTietDonHang>();

        public ICollection<ThanhToan> ThanhToans { get; set; }
            = new List<ThanhToan>();
    }
}