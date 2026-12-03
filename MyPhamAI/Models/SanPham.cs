using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class SanPham
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaSanPham { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? MaVach { get; set; }

        [Required]
        [MaxLength(255)]
        public string TenSanPham { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string DuongDan { get; set; } = string.Empty;

        public int DanhMucId { get; set; }

        public int ThuongHieuId { get; set; }

        [MaxLength(500)]
        public string? MoTaNgan { get; set; }

        public string? MoTaChiTiet { get; set; }

        public string? ThanhPhan { get; set; }

        public string? HuongDanSuDung { get; set; }

        [MaxLength(150)]
        public string? XuatXu { get; set; }

        [MaxLength(100)]
        public string? DungTich { get; set; }

        [MaxLength(50)]
        public string? DonVi { get; set; }

        [Precision(18, 2)]
        public decimal GiaBan { get; set; }

        [Precision(18, 2)]
        public decimal? GiaKhuyenMai { get; set; }

        [Precision(18, 2)]
        public decimal? GiaNhapThamKhao { get; set; }

        public int MucTonToiThieu { get; set; }

        [MaxLength(30)]
        public string TrangThai { get; set; } = "DangBan";

        public bool NoiBat { get; set; }

        public bool SanPhamMoi { get; set; }

        public bool DaXoa { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public DateTime? NgayCapNhat { get; set; }

        public DanhMuc DanhMuc { get; set; } = null!;

        public ThuongHieu ThuongHieu { get; set; } = null!;

        public ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; }
            = new List<HinhAnhSanPham>();

        public ICollection<SanPhamLoaiDa> SanPhamLoaiDas { get; set; }
            = new List<SanPhamLoaiDa>();

        public ICollection<SanPhamCongDung> SanPhamCongDungs { get; set; }
            = new List<SanPhamCongDung>();

        public ICollection<SanPhamThanhPhan> SanPhamThanhPhans { get; set; }
            = new List<SanPhamThanhPhan>();

        public ICollection<DanhGia> DanhGias { get; set; }
            = new List<DanhGia>();

        public ICollection<LoSanPham> LoSanPhams { get; set; }
            = new List<LoSanPham>();
    }
}
