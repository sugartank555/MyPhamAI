using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class CongDung
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenCongDung { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public ICollection<SanPhamCongDung> SanPhamCongDungs { get; set; }
            = new List<SanPhamCongDung>();
    }
}