using Microsoft.EntityFrameworkCore; using MyPhamAI.Data; using MyPhamAI.Interfaces; using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class TonKhoQuanTriService : ITonKhoQuanTriService
{
    private readonly ApplicationDbContext _duLieu; public TonKhoQuanTriService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public async Task<List<TonKhoTongQuanViewModel>> LayDanhSachAsync(string? tuKhoa)
    {
        var homNay=DateTime.Today;var truyVan=_duLieu.TonKhos.Include(x=>x.Kho).Include(x=>x.LoSanPham).ThenInclude(x=>x.SanPham).AsNoTracking();
        if(!string.IsNullOrWhiteSpace(tuKhoa)){var tu=tuKhoa.Trim();truyVan=truyVan.Where(x=>x.Kho.TenKho.Contains(tu)||x.LoSanPham.SanPham.TenSanPham.Contains(tu)||x.LoSanPham.SanPham.MaSanPham.Contains(tu)||x.LoSanPham.SoLo.Contains(tu));}
        var ds=await truyVan.OrderBy(x=>x.LoSanPham.HanSuDung).ToListAsync();
        return ds.Select(x=>new TonKhoTongQuanViewModel{TonKhoId=x.Id,TenKho=x.Kho.TenKho,MaSanPham=x.LoSanPham.SanPham.MaSanPham,TenSanPham=x.LoSanPham.SanPham.TenSanPham,SoLo=x.LoSanPham.SoLo,SoLuong=x.SoLuong,MucTonToiThieu=x.LoSanPham.SanPham.MucTonToiThieu,HanSuDung=x.LoSanPham.HanSuDung,TrangThai=x.LoSanPham.HanSuDung.Date<homNay?"HetHan":x.LoSanPham.HanSuDung.Date<=homNay.AddDays(30)?"SapHetHan":x.SoLuong<=x.LoSanPham.SanPham.MucTonToiThieu?"SapHetHang":"BinhThuong"}).ToList();
    }
}
