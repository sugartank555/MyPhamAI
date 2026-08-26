using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class LoaiDa
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenLoaiDa { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public ICollection<SanPhamLoaiDa> SanPhamLoaiDas { get; set; }
            = new List<SanPhamLoaiDa>();
    }
}