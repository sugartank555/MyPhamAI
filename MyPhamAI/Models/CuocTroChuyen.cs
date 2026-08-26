using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class CuocTroChuyen
    {
        public int Id { get; set; }

        public int? NguoiDungId { get; set; }

        [MaxLength(100)]
        public string? MaPhien { get; set; }

        [MaxLength(255)]
        public string? TieuDe { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public NguoiDung? NguoiDung { get; set; }

        public ICollection<TinNhan> TinNhans { get; set; }
            = new List<TinNhan>();
    }
}