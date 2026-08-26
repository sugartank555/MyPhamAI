using Microsoft.EntityFrameworkCore; using MyPhamAI.Data; using MyPhamAI.Interfaces; using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class PhieuNhapQuanTriService : IPhieuNhapQuanTriService
{
    private readonly ApplicationDbContext _duLieu; public PhieuNhapQuanTriService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public Task<List<PhieuNhap>> LayDanhSachAsync()=>_duLieu.PhieuNhaps.Include(x=>x.NhaCungCap).Include(x=>x.Kho).Include(x=>x.NhanVien).OrderByDescending(x=>x.NgayTao).AsNoTracking().ToListAsync();
    public Task<List<NhaCungCap>> LayNhaCungCapsAsync()=>_duLieu.NhaCungCaps.Where(x=>x.DangHoatDong).OrderBy(x=>x.TenNhaCungCap).AsNoTracking().ToListAsync(); public Task<List<Kho>> LayKhosAsync()=>_duLieu.Khos.Where(x=>x.DangHoatDong).OrderBy(x=>x.TenKho).AsNoTracking().ToListAsync(); public Task<List<SanPham>> LaySanPhamsAsync()=>_duLieu.SanPhams.Where(x=>!x.DaXoa&&x.TrangThai=="DangBan").OrderBy(x=>x.TenSanPham).AsNoTracking().ToListAsync();
    public async Task<string?> TaoAsync(PhieuNhapTaoViewModel d,int nguoiThucHienId)
    {
        if(d.HanSuDung.Date<=DateTime.Today)return "Hạn sử dụng phải sau ngày hiện tại."; if(d.NgaySanXuat is not null&&d.NgaySanXuat>d.HanSuDung)return "Ngày sản xuất phải trước hạn sử dụng.";
        if(!await _duLieu.NhaCungCaps.AnyAsync(x=>x.Id==d.NhaCungCapId&&x.DangHoatDong)||!await _duLieu.Khos.AnyAsync(x=>x.Id==d.KhoId&&x.DangHoatDong)||!await _duLieu.SanPhams.AnyAsync(x=>x.Id==d.SanPhamId&&!x.DaXoa))return "Dữ liệu phiếu nhập không hợp lệ.";
        await using var giaoDich=await _duLieu.Database.BeginTransactionAsync();
        var lo=await _duLieu.LoSanPhams.FirstOrDefaultAsync(x=>x.SanPhamId==d.SanPhamId&&x.SoLo==d.SoLo.Trim());
        if(lo is null){lo=new LoSanPham{SanPhamId=d.SanPhamId,NhaCungCapId=d.NhaCungCapId,SoLo=d.SoLo.Trim(),NgaySanXuat=d.NgaySanXuat,HanSuDung=d.HanSuDung.Date,GiaNhap=d.DonGiaNhap,SoLuongNhap=d.SoLuong};_duLieu.LoSanPhams.Add(lo);await _duLieu.SaveChangesAsync();}
        else {if(lo.NhaCungCapId is not null&&lo.NhaCungCapId!=d.NhaCungCapId)return "Số lô này đã thuộc nhà cung cấp khác."; lo.SoLuongNhap+=d.SoLuong;lo.GiaNhap=d.DonGiaNhap;lo.HanSuDung=d.HanSuDung.Date;}
        var ton=await _duLieu.TonKhos.FirstOrDefaultAsync(x=>x.KhoId==d.KhoId&&x.LoSanPhamId==lo.Id);var truoc=ton?.SoLuong??0;if(ton is null){ton=new TonKho{KhoId=d.KhoId,LoSanPhamId=lo.Id,SoLuong=d.SoLuong,NgayCapNhat=DateTime.UtcNow};_duLieu.TonKhos.Add(ton);}else{ton.SoLuong+=d.SoLuong;ton.NgayCapNhat=DateTime.UtcNow;}
        var ma=$"PN{DateTime.UtcNow:yyyyMMddHHmmssfff}";var phieu=new PhieuNhap{MaPhieuNhap=ma,NhaCungCapId=d.NhaCungCapId,KhoId=d.KhoId,NhanVienId=nguoiThucHienId,TrangThai="DaXacNhan",TongTien=d.SoLuong*d.DonGiaNhap,GhiChu=d.GhiChu?.Trim(),NgayTao=DateTime.UtcNow,NgayXacNhan=DateTime.UtcNow};_duLieu.PhieuNhaps.Add(phieu);await _duLieu.SaveChangesAsync();
        _duLieu.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap{PhieuNhapId=phieu.Id,SanPhamId=d.SanPhamId,LoSanPhamId=lo.Id,SoLuong=d.SoLuong,DonGiaNhap=d.DonGiaNhap,ThanhTien=d.SoLuong*d.DonGiaNhap});_duLieu.LichSuTonKhos.Add(new LichSuTonKho{KhoId=d.KhoId,SanPhamId=d.SanPhamId,LoSanPhamId=lo.Id,LoaiGiaoDich="NhapKho",SoLuongTruoc=truoc,SoLuongThayDoi=d.SoLuong,SoLuongSau=truoc+d.SoLuong,LoaiChungTu="PhieuNhap",MaChungTu=ma,NhanVienId=nguoiThucHienId,GhiChu=d.GhiChu?.Trim(),NgayTao=DateTime.UtcNow});await _duLieu.SaveChangesAsync();await giaoDich.CommitAsync();return null;
    }
}
