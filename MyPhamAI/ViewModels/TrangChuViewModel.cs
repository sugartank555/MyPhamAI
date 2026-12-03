using MyPhamAI.Models;

namespace MyPhamAI.ViewModels;

public class TrangChuViewModel
{
    public List<Banner> Banners { get; set; } = [];
    public List<DanhMuc> DanhMucs { get; set; } = [];
    public List<SanPhamDanhSachViewModel> SanPhamsNoiBat { get; set; } = [];
    public List<DanhMucLuaChonViewModel> CongDungs { get; set; } = [];
    public List<ThanhPhanTrangChuViewModel> ThanhPhans { get; set; } = [];
    public List<BaiViet> BaiVietsMoiNhat { get; set; } = [];
}
