using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class DiaChiGiaoHangChinhSuaViewModel
{
    public int Id{get;set;}[Required,MaxLength(100),Display(Name="Họ tên người nhận")]public string HoTenNguoiNhan{get;set;}=string.Empty;[Required,MaxLength(20),Display(Name="Số điện thoại")]public string SoDienThoai{get;set;}=string.Empty;[Required,MaxLength(100),Display(Name="Tỉnh/Thành phố")]public string TinhThanh{get;set;}=string.Empty;[Required,MaxLength(100),Display(Name="Quận/Huyện")]public string QuanHuyen{get;set;}=string.Empty;[Required,MaxLength(100),Display(Name="Phường/Xã")]public string PhuongXa{get;set;}=string.Empty;[Required,MaxLength(255),Display(Name="Địa chỉ chi tiết")]public string DiaChiChiTiet{get;set;}=string.Empty;[Display(Name="Đặt làm địa chỉ mặc định")]public bool LaDiaChiMacDinh{get;set;}
}
