using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class TuVanDaViewModel{[Required,MaxLength(1000)]public string CauHoi{get;set;}=string.Empty;public string? LoaiDa{get;set;}public bool DeepSeekDaCauHinh{get;set;}public bool DaDungTraLoiDuPhong{get;set;}public List<TinNhanTuVanViewModel> TinNhans{get;set;}=[];public List<GoiYSanPhamTuVanViewModel> GoiYSanPhams{get;set;}=[];}
public class TinNhanTuVanViewModel{public string VaiTro{get;set;}=string.Empty;public string NoiDung{get;set;}=string.Empty;public DateTime NgayTao{get;set;}public List<GoiYSanPhamTuVanViewModel> GoiYSanPhams{get;set;}=[];}
public class GoiYSanPhamTuVanViewModel{public string TenSanPham{get;set;}=string.Empty;public string DuongDan{get;set;}=string.Empty;public decimal Gia{get;set;}}
