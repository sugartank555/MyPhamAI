using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class DatHangViewModel
{
    [Range(1,int.MaxValue,ErrorMessage="Hãy chọn địa chỉ giao hàng.")]public int DiaChiGiaoHangId{get;set;}
    [Required(ErrorMessage="Hãy chọn phương thức thanh toán.")]public string PhuongThucThanhToan{get;set;}="COD";
    [MaxLength(50)]public string? MaGiamGia{get;set;}
    [MaxLength(1000)]public string? GhiChu{get;set;}
    public List<DiaChiLuaChonDatHangViewModel> DiaChis{get;set;}=[];
    public List<ChiTietGioHangViewModel> ChiTiets{get;set;}=[];
    public bool PayOSDaCauHinh{get;set;}
    public decimal TamTinh=>ChiTiets.Sum(x=>x.ThanhTien);public decimal TienGiam{get;set;}public decimal TongTien=>TamTinh-TienGiam;
}
public class DiaChiLuaChonDatHangViewModel{public int Id{get;set;}public string HienThi{get;set;}=string.Empty;public bool LaMacDinh{get;set;}}
public class DonHangHoanTatViewModel
{
    public int DonHangId{get;set;}
    public string MaDonHang{get;set;}=string.Empty;
    public decimal TongTien{get;set;}
    public string PhuongThucThanhToan{get;set;}=string.Empty;
    public string TrangThaiThanhToan{get;set;}=string.Empty;
    public string? DuongDanThanhToan{get;set;}
}
public class KetQuaKiemTraMaGiamGiaViewModel
{
    public bool HopLe { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public decimal TamTinh { get; set; }
    public decimal TienGiam { get; set; }
    public decimal TongTien { get; set; }
}
