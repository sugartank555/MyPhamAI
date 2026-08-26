using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class PhieuKiemKeTaoViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn dòng tồn kho.")][Display(Name="Sản phẩm / kho / lô")]public int TonKhoId{get;set;}
    [Range(0,int.MaxValue,ErrorMessage="Số lượng thực tế không hợp lệ.")][Display(Name="Số lượng thực tế")]public int SoLuongThucTe{get;set;}
    [MaxLength(1000),Display(Name="Ghi chú kiểm kê")]public string? GhiChu{get;set;}
}
