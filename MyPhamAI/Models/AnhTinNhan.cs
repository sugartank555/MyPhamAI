using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models;

public sealed class AnhTinNhan
{
    public int Id { get; set; }
    public int TinNhanId { get; set; }

    [Required, MaxLength(255)]
    public string TenTepGoc { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LoaiNoiDung { get; set; } = string.Empty;

    public long DungLuong { get; set; }

    [Required, MaxLength(500)]
    public string DuongDanGoc { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string DuongDanThumbnail { get; set; } = string.Empty;

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    public TinNhan TinNhan { get; set; } = null!;
}
