using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class DanhGia
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        public int SanPhamId { get; set; }

        public int ChiTietDonHangId { get; set; }

        [Range(1, 5)]
        public int SoSao { get; set; }

        [MaxLength(2000)]
        public string? NoiDung { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "HienThi";

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public NguoiDung NguoiDung { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public ChiTietDonHang ChiTietDonHang { get; set; } = null!;
    }
}