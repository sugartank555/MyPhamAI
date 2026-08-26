using System.Data;using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class PhieuXuatQuanTriService:IPhieuXuatQuanTriService
{
    private readonly ApplicationDbContext _duLieu;public PhieuXuatQuanTriService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public Task<List<PhieuXuat>> LayDanhSachAsync()=>_duLieu.PhieuXuats.Include(x=>x.Kho).Include(x=>x.NhanVien).Include(x=>x.ChiTietPhieuXuats).OrderByDescending(x=>x.NgayTao).AsNoTracking().ToListAsync();
    public Task<List<Kho>> LayKhosAsync()=>_duLieu.Khos.Where(x=>x.DangHoatDong).OrderBy(x=>x.TenKho).AsNoTracking().ToListAsync();
    public async Task<List<SanPham>> LaySanPhamsCoTonAsync(int? khoId){var q=_duLieu.TonKhos.Include(x=>x.LoSanPham).ThenInclude(x=>x.SanPham).Where(x=>x.SoLuong>0&&x.LoSanPham.HanSuDung.Date>=DateTime.Today);if(khoId is not null)q=q.Where(x=>x.KhoId==khoId);return await q.Select(x=>x.LoSanPham.SanPham).Distinct().OrderBy(x=>x.TenSanPham).AsNoTracking().ToListAsync();}
    public async Task<string?> TaoAsync(PhieuXuatTaoViewModel d,int nguoiThucHienId)
    {
        if(!await _duLieu.Khos.AnyAsync(x=>x.Id==d.KhoId&&x.DangHoatDong)||!await _duLieu.SanPhams.AnyAsync(x=>x.Id==d.SanPhamId&&!x.DaXoa))return "Dữ liệu phiếu xuất không hợp lệ.";
        await using var giaoDich=await _duLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var danhSachTon=await _duLieu.TonKhos.Include(x=>x.LoSanPham).Where(x=>x.KhoId==d.KhoId&&x.LoSanPham.SanPhamId==d.SanPhamId&&x.SoLuong>0&&x.LoSanPham.HanSuDung.Date>=DateTime.Today).OrderBy(x=>x.LoSanPham.HanSuDung).ToListAsync();
        if(danhSachTon.Sum(x=>x.SoLuong)<d.SoLuong)return "Tồn khả dụng không đủ hoặc lô đã hết hạn.";
        var ma=$"PX{DateTime.UtcNow:yyyyMMddHHmmssfff}";var phieu=new PhieuXuat{MaPhieuXuat=ma,KhoId=d.KhoId,NhanVienId=nguoiThucHienId,TrangThai="DaXacNhan",GhiChu=d.GhiChu?.Trim(),NgayTao=DateTime.UtcNow,NgayXacNhan=DateTime.UtcNow};_duLieu.PhieuXuats.Add(phieu);await _duLieu.SaveChangesAsync();
        var canXuat=d.SoLuong;foreach(var ton in danhSachTon){if(canXuat==0)break;var lay=Math.Min(ton.SoLuong,canXuat);var truoc=ton.SoLuong;ton.SoLuong-=lay;ton.NgayCapNhat=DateTime.UtcNow;_duLieu.ChiTietPhieuXuats.Add(new ChiTietPhieuXuat{PhieuXuatId=phieu.Id,SanPhamId=d.SanPhamId,LoSanPhamId=ton.LoSanPhamId,SoLuong=lay});_duLieu.LichSuTonKhos.Add(new LichSuTonKho{KhoId=d.KhoId,SanPhamId=d.SanPhamId,LoSanPhamId=ton.LoSanPhamId,LoaiGiaoDich="XuatKho",SoLuongTruoc=truoc,SoLuongThayDoi=-lay,SoLuongSau=ton.SoLuong,LoaiChungTu="PhieuXuat",MaChungTu=ma,NhanVienId=nguoiThucHienId,GhiChu=d.GhiChu?.Trim(),NgayTao=DateTime.UtcNow});canXuat-=lay;}
        await _duLieu.SaveChangesAsync();await giaoDich.CommitAsync();return null;
    }
}
