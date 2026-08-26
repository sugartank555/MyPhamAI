using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.ViewModels;

public class ThuongHieuChinhSuaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên thương hiệu.")]
    [MaxLength(150)]
    [Display(Name = "Tên thương hiệu")]
    public string TenThuongHieu { get; set; } = string.Empty;

    [MaxLength(180)]
    [Display(Name = "Đường dẫn")]
    public string? DuongDan { get; set; }

    [MaxLength(500)]
    [Display(Name = "Đường dẫn logo")]
    public string? Logo { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [MaxLength(100)]
    [Display(Name = "Quốc gia")]
    public string? QuocGia { get; set; }

    [Display(Name = "Hiển thị")]
    public bool HienThi { get; set; } = true;
}
