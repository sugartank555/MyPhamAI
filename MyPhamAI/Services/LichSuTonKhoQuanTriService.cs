using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class LichSuTonKhoQuanTriService:ILichSuTonKhoQuanTriService
{
    private readonly ApplicationDbContext _duLieu;public LichSuTonKhoQuanTriService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public async Task<List<LichSuTonKhoViewModel>> LayDanhSachAsync(string? tuKhoa)
    {
        var q=_duLieu.LichSuTonKhos.Include(x=>x.Kho).Include(x=>x.SanPham).Include(x=>x.LoSanPham).Include(x=>x.NhanVien).AsNoTracking();if(!string.IsNullOrWhiteSpace(tuKhoa)){var tu=tuKhoa.Trim();q=q.Where(x=>x.SanPham.TenSanPham.Contains(tu)||x.SanPham.MaSanPham.Contains(tu)||x.Kho.TenKho.Contains(tu)||(x.MaChungTu!=null&&x.MaChungTu.Contains(tu)));}return await q.OrderByDescending(x=>x.NgayTao).Take(500).Select(x=>new LichSuTonKhoViewModel{TenKho=x.Kho.TenKho,TenSanPham=x.SanPham.TenSanPham,SoLo=x.LoSanPham!=null?x.LoSanPham.SoLo:null,LoaiGiaoDich=x.LoaiGiaoDich,SoLuongTruoc=x.SoLuongTruoc,SoLuongThayDoi=x.SoLuongThayDoi,SoLuongSau=x.SoLuongSau,MaChungTu=x.MaChungTu,NguoiThucHien=x.NhanVien!=null?x.NhanVien.TenDangNhap:null,NgayTao=x.NgayTao}).ToListAsync();
    }
}
