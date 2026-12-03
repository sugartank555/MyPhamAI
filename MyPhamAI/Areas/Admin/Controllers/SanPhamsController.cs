using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class SanPhamsController : Controller
{
    private readonly ISanPhamQuanTriService _sanPhamService;
    public SanPhamsController(ISanPhamQuanTriService sanPhamService) => _sanPhamService = sanPhamService;

    public async Task<IActionResult> Index(string? tuKhoa)
    {
        ViewData["TuKhoa"] = tuKhoa;
        return View(await _sanPhamService.LayDanhSachAsync(tuKhoa));
    }

    [HttpGet]
    public async Task<IActionResult> Tao()
    {
        await NapLuaChonAsync();
        return View("ChinhSua", new SanPhamChinhSuaViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Tao(SanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu);

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var sanPham = await _sanPhamService.LayTheoIdAsync(id);
        if (sanPham is null) return NotFound();
        await NapLuaChonAsync();
        return View("ChinhSua", new SanPhamChinhSuaViewModel { Id = sanPham.Id, MaSanPham = sanPham.MaSanPham, MaVach = sanPham.MaVach, TenSanPham = sanPham.TenSanPham, DuongDan = sanPham.DuongDan, DanhMucId = sanPham.DanhMucId, ThuongHieuId = sanPham.ThuongHieuId, MoTaNgan = sanPham.MoTaNgan, MoTaChiTiet = sanPham.MoTaChiTiet, ThanhPhan = sanPham.ThanhPhan, HuongDanSuDung = sanPham.HuongDanSuDung, XuatXu = sanPham.XuatXu, DungTich = sanPham.DungTich, DonVi = sanPham.DonVi, GiaBan = sanPham.GiaBan, GiaKhuyenMai = sanPham.GiaKhuyenMai, GiaNhapThamKhao = sanPham.GiaNhapThamKhao, MucTonToiThieu = sanPham.MucTonToiThieu, TrangThai = sanPham.TrangThai, NoiBat = sanPham.NoiBat, SanPhamMoi = sanPham.SanPhamMoi, LoaiDaIds = sanPham.SanPhamLoaiDas.Select(x => x.LoaiDaId).ToList(), CongDungIds = sanPham.SanPhamCongDungs.Select(x => x.CongDungId).ToList(), ThanhPhanIds = sanPham.SanPhamThanhPhans.Select(x => x.ThanhPhanId).ToList() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Sua(SanPhamChinhSuaViewModel duLieu) => LuuAsync(duLieu);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        TempData["Loi"] = await _sanPhamService.XoaMemAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> LuuAsync(SanPhamChinhSuaViewModel duLieu)
    {
        if (ModelState.IsValid)
        {
            var loi = await _sanPhamService.LuuAsync(duLieu);
            if (loi is null)
            {
                TempData["ThongBao"] = duLieu.Id == 0 ? "Đã thêm sản phẩm." : "Đã cập nhật sản phẩm.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, loi);
        }
        await NapLuaChonAsync();
        return View("ChinhSua", duLieu);
    }

    private async Task NapLuaChonAsync()
    {
        ViewBag.DanhMucs = new SelectList(await _sanPhamService.LayDanhMucsAsync(), "Id", "TenDanhMuc");
        ViewBag.ThuongHieus = new SelectList(await _sanPhamService.LayThuongHieusAsync(), "Id", "TenThuongHieu");
        ViewBag.LoaiDas = await _sanPhamService.LayLoaiDasAsync();
        ViewBag.CongDungs = await _sanPhamService.LayCongDungsAsync();
        ViewBag.ThanhPhans = await _sanPhamService.LayThanhPhansAsync();
    }
}
