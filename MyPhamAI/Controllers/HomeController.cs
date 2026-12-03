using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IBannerService _bannerService;
        private readonly ISanPhamCongKhaiService _sanPhamService;
        private readonly IDanhMucQuanTriService _danhMucService;
        private readonly IBaiVietService _baiVietService;
        private readonly ApplicationDbContext _duLieu;

        public HomeController(
            ILogger<HomeController> logger,
            IBannerService bannerService,
            ISanPhamCongKhaiService sanPhamService,
            IDanhMucQuanTriService danhMucService,
            IBaiVietService baiVietService,
            ApplicationDbContext duLieu)
        {
            _logger = logger;
            _bannerService = bannerService;
            _sanPhamService = sanPhamService;
            _danhMucService = danhMucService;
            _baiVietService = baiVietService;
            _duLieu = duLieu;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _bannerService.LayCongKhaiAsync();
            var danhMucs = await _danhMucService.LayCongKhaiAsync();
            var sanPhams = await _sanPhamService.LayDanhSachAsync(
                null, null, null, null, null, null, null, "noi-bat", 1);
            var thanhPhans = await LayThanhPhansDangSuDungAsync();
            var baiViets = await _baiVietService.LayCongKhaiMoiNhatAsync(3);

            return View(new TrangChuViewModel
            {
                Banners = banners,
                DanhMucs = danhMucs,
                SanPhamsNoiBat = sanPhams.SanPhams.Take(4).ToList(),
                CongDungs = sanPhams.CongDungs.Take(6).ToList(),
                ThanhPhans = thanhPhans,
                BaiVietsMoiNhat = baiViets
            });
        }

        private async Task<List<ThanhPhanTrangChuViewModel>> LayThanhPhansDangSuDungAsync()
        {
            var sanPhams = await _duLieu.SanPhams
                .Where(x => !x.DaXoa && x.TrangThai == "DangBan")
                .Select(x => new
                {
                    x.Id,
                    x.ThanhPhan,
                    ThanhPhansChuanHoa = x.SanPhamThanhPhans.Select(y => new
                    {
                        y.ThanhPhan.TenThanhPhan,
                        y.ThanhPhan.MoTa
                    }).ToList()
                })
                .AsNoTracking()
                .ToListAsync();

            var thanhPhansTheoSanPham = sanPhams.SelectMany(sanPham =>
            {
                var thanhPhans = sanPham.ThanhPhansChuanHoa
                    .Select(x => new { Ten = x.TenThanhPhan.Trim(), x.MoTa })
                    .Where(x => x.Ten.Length > 0)
                    .ToList();

                thanhPhans.AddRange(TachThanhPhan(sanPham.ThanhPhan)
                    .Select(ten => new
                    {
                        Ten = ten,
                        MoTa = (string?)null
                    }));

                return thanhPhans
                    .GroupBy(x => x.Ten, StringComparer.OrdinalIgnoreCase)
                    .Select(x => new
                    {
                        SanPhamId = sanPham.Id,
                        Ten = x.First().Ten,
                        MoTa = x.Select(y => y.MoTa).FirstOrDefault(y => !string.IsNullOrWhiteSpace(y))
                    });
            }).ToList();

            var thongKeThanhPhans = thanhPhansTheoSanPham
                .GroupBy(x => x.Ten, StringComparer.OrdinalIgnoreCase)
                .Select(nhom => new
                {
                    Ten = nhom.First().Ten,
                    MoTa = nhom.Select(x => x.MoTa).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)),
                    SoSanPham = nhom.Select(x => x.SanPhamId).Distinct().Count()
                })
                .OrderByDescending(x => x.SoSanPham)
                .ThenBy(x => x.Ten)
                .Take(4)
                .ToList();

            return thongKeThanhPhans.Select(x => new ThanhPhanTrangChuViewModel
            {
                TenThanhPhan = x.Ten,
                MoTa = x.MoTa ?? $"Có trong {x.SoSanPham} sản phẩm đang bán."
            }).ToList();
        }

        private static IEnumerable<string> TachThanhPhan(string? noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                return [];
            }

            char[] kyTuPhanCach = [',', ';', '|', '\r', '\n'];
            return noiDung.Split(kyTuPhanCach, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.TrimStart('-', '–', '—', '•').Trim())
                .Where(x => x.Length > 0);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
