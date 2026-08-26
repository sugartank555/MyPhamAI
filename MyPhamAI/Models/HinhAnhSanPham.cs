using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class HinhAnhSanPham
    {
        public int Id { get; set; }

        public int SanPhamId { get; set; }

        [Required]
        [MaxLength(500)]
        public string DuongDan { get; set; } = string.Empty;

        public bool LaAnhChinh { get; set; }

        public int ThuTu { get; set; }

        public SanPham SanPham { get; set; } = null!;
    }
}