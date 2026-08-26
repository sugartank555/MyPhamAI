using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class DiaChiGiaoHang
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        [Required]
        [MaxLength(100)]
        public string HoTenNguoiNhan { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TinhThanh { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string QuanHuyen { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PhuongXa { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string DiaChiChiTiet { get; set; } = string.Empty;

        public bool LaDiaChiMacDinh { get; set; }

        public NguoiDung NguoiDung { get; set; } = null!;
    }
}