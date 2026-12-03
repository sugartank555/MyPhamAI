using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models;

public class ThanhPhan
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string TenThanhPhan { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MoTa { get; set; }

    public ICollection<SanPhamThanhPhan> SanPhamThanhPhans { get; set; } = new List<SanPhamThanhPhan>();
}
