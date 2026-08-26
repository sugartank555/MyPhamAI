using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class PhieuNhapTaoViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn nhà cung cấp.")] [Display(Name="Nhà cung cấp")] public int NhaCungCapId { get; set; }
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn kho.")] [Display(Name="Kho nhập")] public int KhoId { get; set; }
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn sản phẩm.")] [Display(Name="Sản phẩm")] public int SanPhamId { get; set; }
    [Required,MaxLength(100),Display(Name="Số lô")] public string SoLo { get; set; }=string.Empty;
    [DataType(DataType.Date),Display(Name="Ngày sản xuất")] public DateTime? NgaySanXuat { get; set; }
    [Required,DataType(DataType.Date),Display(Name="Hạn sử dụng")] public DateTime HanSuDung { get; set; }=DateTime.Today.AddYears(1);
    [Range(1,int.MaxValue),Display(Name="Số lượng")] public int SoLuong { get; set; }
    [Range(0,double.MaxValue),Display(Name="Đơn giá nhập")] public decimal DonGiaNhap { get; set; }
    [MaxLength(1000),Display(Name="Ghi chú")] public string? GhiChu { get; set; }
}
