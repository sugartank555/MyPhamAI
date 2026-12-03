using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class TrangChuController : Controller
{
    private readonly ApplicationDbContext _duLieu;
    public TrangChuController(ApplicationDbContext duLieu) => _duLieu = duLieu;
    public async Task<IActionResult> Index()
    {
        var homNay = DateTime.UtcNow.Date;
        var tuNgay = homNay.AddDays(-6);
        var doanhThu = await _duLieu.DonHangs.Where(x => x.TrangThaiDonHang == "DaGiao" && x.NgayTao >= tuNgay).GroupBy(x => x.NgayTao.Date).Select(x => new { Ngay=x.Key, GiaTri=x.Sum(y=>y.TongTien) }).ToListAsync();
        var ton = await _duLieu.SanPhams.Where(x=>!x.DaXoa).Select(x=>new {x.Id,x.MucTonToiThieu, SoLuong=_duLieu.TonKhos.Where(t=>t.LoSanPham.SanPhamId==x.Id).Sum(t=>(int?)t.SoLuong)??0}).ToListAsync();
        var m = new TongQuanQuanTriViewModel { DonHangHomNay=await _duLieu.DonHangs.CountAsync(x=>x.NgayTao>=homNay), DoanhThuHomNay=doanhThu.Where(x=>x.Ngay==homNay).Sum(x=>x.GiaTri), SanPhamSapHet=ton.Count(x=>x.SoLuong<=x.MucTonToiThieu), DonChoXacNhan=await _duLieu.DonHangs.CountAsync(x=>x.TrangThaiDonHang=="ChoXacNhan"), DonMoi=await _duLieu.DonHangs.OrderByDescending(x=>x.NgayTao).Take(6).Select(x=>new DonHangTongQuanViewModel{Id=x.Id,Ma=x.MaDonHang,Khach=x.HoTenNguoiNhan,TongTien=x.TongTien,TrangThai=x.TrangThaiDonHang}).ToListAsync() };
        for(var i=0;i<7;i++){var ngay=tuNgay.AddDays(i);m.DoanhThu7Ngay.Add(new DoanhThuNgayViewModel{Ngay=ngay.ToLocalTime().ToString("dd/MM"),GiaTri=doanhThu.Where(x=>x.Ngay==ngay).Sum(x=>x.GiaTri)});}return View(m);
    }
}
