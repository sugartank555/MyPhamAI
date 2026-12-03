using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class NguoiDung
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string MatKhauMaHoa { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? HoTen { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [Required]
        [MaxLength(30)]
        public string VaiTro { get; set; } = "KhachHang";

        public bool DangHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public GioHang? GioHang { get; set; }

        public ICollection<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; }
            = new List<DiaChiGiaoHang>();

        public ICollection<DonHang> DonHangs { get; set; }
            = new List<DonHang>();

        public ICollection<SanPhamYeuThich> SanPhamYeuThichs { get; set; }
            = new List<SanPhamYeuThich>();

        public ICollection<DanhGia> DanhGias { get; set; }
            = new List<DanhGia>();

        public ICollection<CuocTroChuyen> CuocTroChuyens { get; set; }
            = new List<CuocTroChuyen>();

        public ICollection<CuocTroChuyen> CuocTroChuyenPhuTrachs { get; set; }
            = new List<CuocTroChuyen>();
    }
}
