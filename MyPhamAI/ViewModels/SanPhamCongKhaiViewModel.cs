namespace MyPhamAI.ViewModels;
public class SanPhamCongKhaiViewModel
{
    public List<SanPhamDanhSachViewModel> SanPhams { get; set; } = [];
    public List<DanhMucLuaChonViewModel> DanhMucs { get; set; } = [];
    public List<DanhMucLuaChonViewModel> ThuongHieus { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? DanhMucId { get; set; }
    public int? ThuongHieuId { get; set; }
}
public class DanhMucLuaChonViewModel{public int Id{get;set;}public string Ten{get;set;}=string.Empty;}
