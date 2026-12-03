using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.ViewModels;

public class DanhMucChinhSuaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [MaxLength(150)]
    [Display(Name = "Tên danh mục")]
    public string TenDanhMuc { get; set; } = string.Empty;

    [MaxLength(180)]
    [Display(Name = "Đường dẫn")]
    public string? DuongDan { get; set; }

    [MaxLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Ảnh danh mục")]
    public IFormFile? TepAnh { get; set; }

    public string? HinhAnhHienTai { get; set; }

    [Display(Name = "Hiển thị")]
    public bool HienThi { get; set; } = true;
}
