using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class QuetMaVachService:IQuetMaVachService
{
    private readonly ApplicationDbContext _duLieu;public QuetMaVachService(ApplicationDbContext duLieu)=>_duLieu=duLieu;
    public Task<KetQuaQuetMaVachViewModel?> TimSanPhamAsync(string maVach){var ma=maVach.Trim();return _duLieu.SanPhams.Include(x=>x.ThuongHieu).Where(x=>!x.DaXoa&&x.MaVach==ma).Select(x=>new KetQuaQuetMaVachViewModel{Id=x.Id,MaSanPham=x.MaSanPham,MaVach=x.MaVach!,TenSanPham=x.TenSanPham,TenThuongHieu=x.ThuongHieu.TenThuongHieu,TrangThai=x.TrangThai,AnhChinh=x.HinhAnhSanPhams.OrderByDescending(a=>a.LaAnhChinh).ThenBy(a=>a.ThuTu).Select(a=>a.DuongDan).FirstOrDefault()}).AsNoTracking().FirstOrDefaultAsync();}
}
