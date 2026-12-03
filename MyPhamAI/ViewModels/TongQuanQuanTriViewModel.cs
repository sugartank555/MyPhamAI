namespace MyPhamAI.ViewModels;
public class TongQuanQuanTriViewModel{public int DonHangHomNay{get;set;}public decimal DoanhThuHomNay{get;set;}public int SanPhamSapHet{get;set;}public int DonChoXacNhan{get;set;}public List<DonHangTongQuanViewModel> DonMoi{get;set;}=[];public List<DoanhThuNgayViewModel> DoanhThu7Ngay{get;set;}=[];}
public class DonHangTongQuanViewModel{public int Id{get;set;}public string Ma{get;set;}=string.Empty;public string Khach{get;set;}=string.Empty;public decimal TongTien{get;set;}public string TrangThai{get;set;}=string.Empty;}
public class DoanhThuNgayViewModel{public string Ngay{get;set;}=string.Empty;public decimal GiaTri{get;set;}}
