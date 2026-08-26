using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.Models;using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class GioHangService:IGioHangService
{
    private readonly ApplicationDbContext _duLieu;public GioHangService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public async Task<GioHangViewModel> LayAsync(int nguoiDungId)
    {
        var gio=await _duLieu.GioHangs.Include(x=>x.ChiTietGioHangs).ThenInclude(x=>x.SanPham).ThenInclude(x=>x.HinhAnhSanPhams).AsNoTracking().FirstOrDefaultAsync(x=>x.NguoiDungId==nguoiDungId);if(gio is null)return new GioHangViewModel();
        return new GioHangViewModel{ChiTiets=gio.ChiTietGioHangs.Where(x=>!x.SanPham.DaXoa&&x.SanPham.TrangThai=="DangBan").Select(x=>new ChiTietGioHangViewModel{Id=x.Id,SanPhamId=x.SanPhamId,TenSanPham=x.SanPham.TenSanPham,DuongDan=x.SanPham.DuongDan,AnhChinh=x.SanPham.HinhAnhSanPhams.OrderByDescending(a=>a.LaAnhChinh).ThenBy(a=>a.ThuTu).Select(a=>a.DuongDan).FirstOrDefault(),SoLuong=x.SoLuong,DonGia=x.SanPham.GiaKhuyenMai??x.SanPham.GiaBan,SoLuongKhaDung=_duLieu.TonKhos.Where(t=>t.LoSanPham.SanPhamId==x.SanPhamId&&t.SoLuong>0&&t.LoSanPham.HanSuDung.Date>=DateTime.Today).Sum(t=>t.SoLuong)}).ToList()};
    }
    public async Task<string?> ThemAsync(int nguoiDungId,int sanPhamId,int soLuong)
    {
        if(soLuong<1)return "Số lượng không hợp lệ.";var sp=await _duLieu.SanPhams.FirstOrDefaultAsync(x=>x.Id==sanPhamId&&!x.DaXoa&&x.TrangThai=="DangBan");if(sp is null)return "Sản phẩm không còn được bán.";var ton=await SoLuongKhaDungAsync(sanPhamId);if(ton<soLuong)return "Số lượng yêu cầu vượt quá tồn khả dụng.";var gio=await _duLieu.GioHangs.Include(x=>x.ChiTietGioHangs).FirstOrDefaultAsync(x=>x.NguoiDungId==nguoiDungId);if(gio is null){gio=new GioHang{NguoiDungId=nguoiDungId,NgayTao=DateTime.UtcNow};_duLieu.GioHangs.Add(gio);await _duLieu.SaveChangesAsync();}var chiTiet=gio.ChiTietGioHangs.FirstOrDefault(x=>x.SanPhamId==sanPhamId);if(chiTiet is null){_duLieu.ChiTietGioHangs.Add(new ChiTietGioHang{GioHangId=gio.Id,SanPhamId=sanPhamId,SoLuong=soLuong,DonGia=sp.GiaKhuyenMai??sp.GiaBan});}else{if(chiTiet.SoLuong+soLuong>ton)return "Tổng số lượng trong giỏ vượt quá tồn khả dụng.";chiTiet.SoLuong+=soLuong;chiTiet.DonGia=sp.GiaKhuyenMai??sp.GiaBan;}gio.NgayCapNhat=DateTime.UtcNow;await _duLieu.SaveChangesAsync();return null;
    }
    public async Task<string?> CapNhatAsync(int nguoiDungId,int chiTietId,int soLuong){var ct=await _duLieu.ChiTietGioHangs.Include(x=>x.GioHang).FirstOrDefaultAsync(x=>x.Id==chiTietId&&x.GioHang.NguoiDungId==nguoiDungId);if(ct is null)return "Không tìm thấy sản phẩm trong giỏ.";if(soLuong<=0){_duLieu.ChiTietGioHangs.Remove(ct);await _duLieu.SaveChangesAsync();return null;}if(soLuong>await SoLuongKhaDungAsync(ct.SanPhamId))return "Số lượng yêu cầu vượt quá tồn khả dụng.";ct.SoLuong=soLuong;ct.GioHang.NgayCapNhat=DateTime.UtcNow;await _duLieu.SaveChangesAsync();return null;}
    public async Task<string?> XoaAsync(int nguoiDungId,int chiTietId){var ct=await _duLieu.ChiTietGioHangs.Include(x=>x.GioHang).FirstOrDefaultAsync(x=>x.Id==chiTietId&&x.GioHang.NguoiDungId==nguoiDungId);if(ct is null)return "Không tìm thấy sản phẩm trong giỏ.";_duLieu.ChiTietGioHangs.Remove(ct);await _duLieu.SaveChangesAsync();return null;}
    private Task<int> SoLuongKhaDungAsync(int sanPhamId)=>_duLieu.TonKhos.Where(x=>x.LoSanPham.SanPhamId==sanPhamId&&x.SoLuong>0&&x.LoSanPham.HanSuDung.Date>=DateTime.Today).SumAsync(x=>x.SoLuong);
}
