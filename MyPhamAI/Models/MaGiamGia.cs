using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class MaGiamGia
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ma { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string LoaiGiam { get; set; } = "PhanTram";

        [Precision(18, 2)]
        public decimal GiaTriGiam { get; set; }

        [Precision(18, 2)]
        public decimal GiaTriDonToiThieu { get; set; }

        [Precision(18, 2)]
        public decimal? MucGiamToiDa { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public int? GioiHanSuDung { get; set; }

        public int SoLuotDaDung { get; set; }

        public bool DangHoatDong { get; set; } = true;

        public ICollection<DonHang> DonHangs { get; set; }
            = new List<DonHang>();

        public ICollection<LichSuSuDungMaGiamGia> LichSuSuDungMaGiamGias { get; set; }
            = new List<LichSuSuDungMaGiamGia>();
    }
}