using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class SanPhamCongKhaiService:ISanPhamCongKhaiService
{
    private readonly ApplicationDbContext _duLieu;public SanPhamCongKhaiService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public async Task<SanPhamCongKhaiViewModel> LayDanhSachAsync(string? tuKhoa,int? danhMucId,int? thuongHieuId)
    {
        var q=_duLieu.SanPhams.Include(x=>x.DanhMuc).Include(x=>x.ThuongHieu).Include(x=>x.HinhAnhSanPhams).Where(x=>!x.DaXoa&&x.TrangThai=="DangBan"&&x.DanhMuc.HienThi&&!x.DanhMuc.DaXoa&&x.ThuongHieu.HienThi&&!x.ThuongHieu.DaXoa);
        if(!string.IsNullOrWhiteSpace(tuKhoa)){var tu=tuKhoa.Trim();q=q.Where(x=>x.TenSanPham.Contains(tu)||x.ThuongHieu.TenThuongHieu.Contains(tu)||x.DanhMuc.TenDanhMuc.Contains(tu));}if(danhMucId is not null)q=q.Where(x=>x.DanhMucId==danhMucId);if(thuongHieuId is not null)q=q.Where(x=>x.ThuongHieuId==thuongHieuId);
        return new SanPhamCongKhaiViewModel{TuKhoa=tuKhoa,DanhMucId=danhMucId,ThuongHieuId=thuongHieuId,SanPhams=await q.OrderByDescending(x=>x.NoiBat).ThenByDescending(x=>x.NgayTao).Select(x=>new SanPhamDanhSachViewModel{Id=x.Id,TenSanPham=x.TenSanPham,DuongDan=x.DuongDan,TenThuongHieu=x.ThuongHieu.TenThuongHieu,TenDanhMuc=x.DanhMuc.TenDanhMuc,GiaBan=x.GiaBan,GiaKhuyenMai=x.GiaKhuyenMai,AnhChinh=x.HinhAnhSanPhams.OrderByDescending(a=>a.LaAnhChinh).ThenBy(a=>a.ThuTu).Select(a=>a.DuongDan).FirstOrDefault()}).AsNoTracking().ToListAsync(),DanhMucs=await _duLieu.DanhMucs.Where(x=>!x.DaXoa&&x.HienThi).OrderBy(x=>x.TenDanhMuc).Select(x=>new DanhMucLuaChonViewModel{Id=x.Id,Ten=x.TenDanhMuc}).AsNoTracking().ToListAsync(),ThuongHieus=await _duLieu.ThuongHieus.Where(x=>!x.DaXoa&&x.HienThi).OrderBy(x=>x.TenThuongHieu).Select(x=>new DanhMucLuaChonViewModel{Id=x.Id,Ten=x.TenThuongHieu}).AsNoTracking().ToListAsync()};
    }
    public Task<SanPham?> LayChiTietAsync(string duongDan)=>_duLieu.SanPhams.Include(x=>x.DanhMuc).Include(x=>x.ThuongHieu).Include(x=>x.HinhAnhSanPhams).Include(x=>x.SanPhamLoaiDas).ThenInclude(x=>x.LoaiDa).Include(x=>x.SanPhamCongDungs).ThenInclude(x=>x.CongDung).AsNoTracking().FirstOrDefaultAsync(x=>x.DuongDan==duongDan&&!x.DaXoa&&x.TrangThai=="DangBan");
}
