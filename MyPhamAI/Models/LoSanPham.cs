using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class LoSanPham
    {
        public int Id { get; set; }

        public int SanPhamId { get; set; }

        public int? NhaCungCapId { get; set; }

        [Required]
        [MaxLength(100)]
        public string SoLo { get; set; } = string.Empty;

        public DateTime? NgaySanXuat { get; set; }

        public DateTime HanSuDung { get; set; }

        [Precision(18, 2)]
        public decimal GiaNhap { get; set; }

        public int SoLuongNhap { get; set; }

        public SanPham SanPham { get; set; } = null!;

        public NhaCungCap? NhaCungCap { get; set; }

        public ICollection<TonKho> TonKhos { get; set; }
            = new List<TonKho>();
    }
}