using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class NhaCungCapChinhSuaViewModel
{
    public int Id { get; set; }
    [Required, MaxLength(50), Display(Name = "Mã nhà cung cấp")] public string MaNhaCungCap { get; set; } = string.Empty;
    [Required, MaxLength(200), Display(Name = "Tên nhà cung cấp")] public string TenNhaCungCap { get; set; } = string.Empty;
    [MaxLength(100), Display(Name = "Người liên hệ")] public string? NguoiLienHe { get; set; }
    [MaxLength(20), Display(Name = "Số điện thoại")] public string? SoDienThoai { get; set; }
    [MaxLength(150), EmailAddress, Display(Name = "Email")] public string? Email { get; set; }
    [MaxLength(500), Display(Name = "Địa chỉ")] public string? DiaChi { get; set; }
    [Display(Name = "Đang hoạt động")] public bool DangHoatDong { get; set; } = true;
}
