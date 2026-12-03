using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class HoSoCaNhanViewModel{public string TenDangNhap{get;set;}=string.Empty;public string Email{get;set;}=string.Empty;[Required,MaxLength(100)]public string HoTen{get;set;}=string.Empty;[Required,Phone,MaxLength(20)]public string SoDienThoai{get;set;}=string.Empty;}
