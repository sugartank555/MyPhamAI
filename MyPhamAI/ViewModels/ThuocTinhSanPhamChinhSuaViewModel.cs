using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.ViewModels;

public class ThuocTinhSanPhamChinhSuaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên.")]
    [MaxLength(100)]
    [Display(Name = "Tên")]
    public string Ten { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }
}
