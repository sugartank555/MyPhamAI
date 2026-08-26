using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class KetQuaDuBaoTonKho
    {
        public int Id { get; set; }

        public int SanPhamId { get; set; }

        public DateTime NgayDuBao { get; set; }

        public int SoNgayDuBao { get; set; } = 30;

        public int TonHienTai { get; set; }

        [Precision(18, 2)]
        public decimal NhuCauDuBao { get; set; }

        public int TonAnToan { get; set; }

        public int SoLuongDeXuatNhap { get; set; }

        [MaxLength(30)]
        public string MucDoCanhBao { get; set; } = "BinhThuong";

        [MaxLength(100)]
        public string? ThuatToan { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public SanPham SanPham { get; set; } = null!;
    }
}