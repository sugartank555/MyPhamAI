using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class CuocTroChuyen
    {
        public int Id { get; set; }

        public int? NguoiDungId { get; set; }

        public int? NhanVienPhuTrachId { get; set; }

        [Required]
        [MaxLength(30)]
        public string Loai { get; set; } = "TuVanAI";

        [Required]
        [MaxLength(30)]
        public string TrangThai { get; set; } = "KhongApDung";

        [MaxLength(100)]
        public string? MaPhien { get; set; }

        [MaxLength(255)]
        public string? TieuDe { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public DateTime? NgayNhan { get; set; }

        public DateTime? NgayDong { get; set; }

        public NguoiDung? NguoiDung { get; set; }

        public NguoiDung? NhanVienPhuTrach { get; set; }

        public ICollection<TinNhan> TinNhans { get; set; }
            = new List<TinNhan>();
    }
}
