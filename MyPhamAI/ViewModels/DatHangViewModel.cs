using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class DatHangViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Hãy chọn địa chỉ giao hàng.")]public int DiaChiGiaoHangId{get;set;}
    [Required(ErrorMessage="Hãy chọn phương thức thanh toán.")]public string PhuongThucThanhToan{get;set;}="COD";
    [MaxLength(1000)]public string? GhiChu{get;set;}
    public List<DiaChiLuaChonDatHangViewModel> DiaChis{get;set;}=[];
    public List<ChiTietGioHangViewModel> ChiTiets{get;set;}=[];
    public decimal TongTien=>ChiTiets.Sum(x=>x.ThanhTien);
}
public class DiaChiLuaChonDatHangViewModel{public int Id{get;set;}public string HienThi{get;set;}=string.Empty;public bool LaMacDinh{get;set;}}
public class DonHangHoanTatViewModel{public string MaDonHang{get;set;}=string.Empty;public decimal TongTien{get;set;}public string PhuongThucThanhToan{get;set;}=string.Empty;}
