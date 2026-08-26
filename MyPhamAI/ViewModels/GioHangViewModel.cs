namespace MyPhamAI.ViewModels;
public class GioHangViewModel{public List<ChiTietGioHangViewModel> ChiTiets{get;set;}=[];public decimal TongTien=>ChiTiets.Sum(x=>x.ThanhTien);}
public class ChiTietGioHangViewModel{public int Id{get;set;}public int SanPhamId{get;set;}public string TenSanPham{get;set;}=string.Empty;public string DuongDan{get;set;}=string.Empty;public string? AnhChinh{get;set;}public int SoLuong{get;set;}public int SoLuongKhaDung{get;set;}public decimal DonGia{get;set;}public decimal ThanhTien=>DonGia*SoLuong;}
