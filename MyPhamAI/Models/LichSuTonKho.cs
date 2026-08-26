using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class LichSuTonKho
    {
        public int Id { get; set; }

        public int KhoId { get; set; }

        public int SanPhamId { get; set; }

        public int? LoSanPhamId { get; set; }

        [Required]
        [MaxLength(50)]
        public string LoaiGiaoDich { get; set; } = string.Empty;

        public int SoLuongTruoc { get; set; }

        public int SoLuongThayDoi { get; set; }

        public int SoLuongSau { get; set; }

        [MaxLength(50)]
        public string? LoaiChungTu { get; set; }

        [MaxLength(50)]
        public string? MaChungTu { get; set; }

        public int? NhanVienId { get; set; }

        [MaxLength(1000)]
        public string? GhiChu { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public Kho Kho { get; set; } = null!;

        public SanPham SanPham { get; set; } = null!;

        public LoSanPham? LoSanPham { get; set; }

        public NguoiDung? NhanVien { get; set; }
    }
}