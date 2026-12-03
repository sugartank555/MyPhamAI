namespace MyPhamAI.ViewModels;
public class SanPhamCongKhaiViewModel
{
    public List<SanPhamDanhSachViewModel> SanPhams { get; set; } = [];
    public List<DanhMucLuaChonViewModel> DanhMucs { get; set; } = [];
    public List<DanhMucLuaChonViewModel> ThuongHieus { get; set; } = [];
    public List<DanhMucLuaChonViewModel> LoaiDas { get; set; } = [];
    public List<DanhMucLuaChonViewModel> CongDungs { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? DanhMucId { get; set; }
    public int? ThuongHieuId { get; set; }
    public int? LoaiDaId { get; set; }
    public int? CongDungId { get; set; }
    public decimal? GiaTu { get; set; }
    public decimal? GiaDen { get; set; }
    public string? SapXep { get; set; }
    public string? CauHoiAI { get; set; }
    public int Trang { get; set; } = 1;
    public int TongTrang { get; set; }
}
public class DanhMucLuaChonViewModel{public int Id{get;set;}public string Ten{get;set;}=string.Empty;}

public class DuLieuTimKiemAIViewModel
{
    public List<DanhMucLuaChonViewModel> DanhMucs { get; set; } = [];
    public List<DanhMucLuaChonViewModel> ThuongHieus { get; set; } = [];
    public List<DanhMucLuaChonViewModel> LoaiDas { get; set; } = [];
    public List<DanhMucLuaChonViewModel> CongDungs { get; set; } = [];
}

public class KetQuaTimKiemAIViewModel
{
    public string? TuKhoa { get; set; }
    public int? DanhMucId { get; set; }
    public int? ThuongHieuId { get; set; }
    public int? LoaiDaId { get; set; }
    public int? CongDungId { get; set; }
    public decimal? GiaTu { get; set; }
    public decimal? GiaDen { get; set; }
    public string? SapXep { get; set; }
}
