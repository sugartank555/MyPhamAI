using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.Models
{
    public class TinNhan
    {
        public int Id { get; set; }

        public int CuocTroChuyenId { get; set; }

        public int? NguoiGuiId { get; set; }

        [Required]
        [MaxLength(30)]
        public string VaiTroNguoiGui { get; set; } = string.Empty;

        [Required]
        public string NoiDung { get; set; } = string.Empty;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        public CuocTroChuyen CuocTroChuyen { get; set; } = null!;

        public NguoiDung? NguoiGui { get; set; }

        public AnhTinNhan? Anh { get; set; }
    }
}
