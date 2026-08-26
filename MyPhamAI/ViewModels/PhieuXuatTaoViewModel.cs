using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class PhieuXuatTaoViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn kho.")][Display(Name="Kho xuất")]public int KhoId{get;set;}
    [Range(1,int.MaxValue,ErrorMessage="Vui lòng chọn sản phẩm.")][Display(Name="Sản phẩm")]public int SanPhamId{get;set;}
    [Range(1,int.MaxValue,ErrorMessage="Số lượng phải lớn hơn 0.")][Display(Name="Số lượng xuất")]public int SoLuong{get;set;}
    [MaxLength(1000),Display(Name="Ghi chú")]public string? GhiChu{get;set;}
}
