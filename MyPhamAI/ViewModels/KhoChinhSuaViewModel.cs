using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class KhoChinhSuaViewModel
{
    public int Id { get; set; }
    [Required, MaxLength(50), Display(Name = "Mã kho")] public string MaKho { get; set; } = string.Empty;
    [Required, MaxLength(150), Display(Name = "Tên kho")] public string TenKho { get; set; } = string.Empty;
    [MaxLength(500), Display(Name = "Địa chỉ")] public string? DiaChi { get; set; }
    [Display(Name = "Đang hoạt động")] public bool DangHoatDong { get; set; } = true;
}
