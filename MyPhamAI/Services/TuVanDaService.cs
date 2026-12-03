using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class TuVanDaService : ITuVanDaService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly IDeepSeekService _deepSeek;

    public TuVanDaService(ApplicationDbContext duLieu, IDeepSeekService deepSeek)
    {
        _duLieu = duLieu;
        _deepSeek = deepSeek;
    }

    public async Task<TuVanDaViewModel> LayAsync(int nguoiDungId)
    {
        var cuocTroChuyen = await _duLieu.CuocTroChuyens
            .Include(x => x.TinNhans)
            .Where(x => x.NguoiDungId == nguoiDungId && x.Loai == "TuVanAI")
            .OrderByDescending(x => x.NgayCapNhat ?? x.NgayTao)
            .FirstOrDefaultAsync();

        var model = new TuVanDaViewModel
        {
            DeepSeekDaCauHinh = _deepSeek.DaCauHinh,
            TinNhans = cuocTroChuyen?.TinNhans
                .OrderBy(x => x.NgayTao)
                .Select(x => new TinNhanTuVanViewModel
                {
                    VaiTro = x.VaiTroNguoiGui,
                    NoiDung = x.VaiTroNguoiGui == "KhachHang"
                        ? x.NoiDung
                        : LamSachDinhDangAI(x.NoiDung),
                    NgayTao = x.NgayTao
                }).ToList() ?? []
        };

        // Match only products actually named in assistant replies, including history.
        var noiDungTraLoi = string.Join("\n", model.TinNhans
            .Where(x => x.VaiTro != "KhachHang").Select(x => x.NoiDung));
        if (!string.IsNullOrWhiteSpace(noiDungTraLoi))
        {
            var sanPhams = await _duLieu.SanPhams
                .Where(x => !x.DaXoa && x.TrangThai == "DangBan"
                    && x.DanhMuc.HienThi && !x.DanhMuc.DaXoa
                    && x.ThuongHieu.HienThi && !x.ThuongHieu.DaXoa
                    && x.TenSanPham != "" && noiDungTraLoi.Contains(x.TenSanPham))
                .Select(x => new GoiYSanPhamTuVanViewModel
                {
                    TenSanPham = x.TenSanPham,
                    DuongDan = x.DuongDan,
                    Gia = x.GiaKhuyenMai ?? x.GiaBan
                }).AsNoTracking().ToListAsync();
            foreach (var tinNhan in model.TinNhans.Where(x => x.VaiTro != "KhachHang"))
            {
                tinNhan.GoiYSanPhams = sanPhams
                    .Where(x => tinNhan.NoiDung.Contains(x.TenSanPham, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => tinNhan.NoiDung.IndexOf(x.TenSanPham, StringComparison.OrdinalIgnoreCase))
                    .Take(4).ToList();
            }
        }
        model.GoiYSanPhams = model.TinNhans.LastOrDefault(x => x.VaiTro != "KhachHang")?.GoiYSanPhams ?? [];
        return model;
    }

    public async Task<TuVanDaViewModel> GuiAsync(int nguoiDungId, string cauHoi, string? loaiDa)
    {
        var cuocTroChuyen = await _duLieu.CuocTroChuyens
            .Include(x => x.TinNhans)
            .Where(x => x.NguoiDungId == nguoiDungId && x.Loai == "TuVanAI")
            .OrderByDescending(x => x.NgayCapNhat ?? x.NgayTao)
            .FirstOrDefaultAsync()
            ?? new CuocTroChuyen
            {
                NguoiDungId = nguoiDungId,
                Loai = "TuVanAI",
                TrangThai = "KhongApDung",
                TieuDe = "Tư vấn chăm sóc da",
                NgayTao = DateTime.UtcNow
            };

        if (cuocTroChuyen.Id == 0) _duLieu.CuocTroChuyens.Add(cuocTroChuyen);

        var sanPhams = await LaySanPhamGoiYAsync(cauHoi, loaiDa);
        var lichSu = cuocTroChuyen.TinNhans
            .OrderBy(x => x.NgayTao)
            .Select(x => (x.VaiTroNguoiGui, x.NoiDung))
            .ToList();
        var danhMucChoAI = sanPhams.Take(12)
            .Select(x => (x.TenSanPham, x.MoTaNgan ?? "Sản phẩm chăm sóc da"))
            .ToList();

        var traLoi = await _deepSeek.TuVanDaAsync(cauHoi, loaiDa, lichSu, danhMucChoAI);
        var dungTraLoiDuPhong = string.IsNullOrWhiteSpace(traLoi);
        traLoi = LamSachDinhDangAI(dungTraLoiDuPhong
            ? TaoTraLoiDuPhong(cauHoi, loaiDa)
            : traLoi!);

        var ngayGui = DateTime.UtcNow;
        cuocTroChuyen.TinNhans.Add(new TinNhan
        {
            VaiTroNguoiGui = "KhachHang",
            NoiDung = cauHoi.Trim(),
            NgayTao = ngayGui
        });
        cuocTroChuyen.TinNhans.Add(new TinNhan
        {
            VaiTroNguoiGui = "TroLyAI",
            NoiDung = traLoi,
            NgayTao = ngayGui.AddMilliseconds(1)
        });
        cuocTroChuyen.NgayCapNhat = DateTime.UtcNow;
        await _duLieu.SaveChangesAsync();

        var model = await LayAsync(nguoiDungId);
        model.LoaiDa = loaiDa;
        model.DaDungTraLoiDuPhong = dungTraLoiDuPhong;
        return model;
    }

    private async Task<List<SanPham>> LaySanPhamGoiYAsync(string cauHoi, string? loaiDa)
    {
        var tuKhoa = cauHoi.Trim();
        var loaiDaChon = loaiDa?.Trim();

        return await _duLieu.SanPhams
            .Where(x => !x.DaXoa && x.TrangThai == "DangBan"
                && x.DanhMuc.HienThi && !x.DanhMuc.DaXoa
                && x.ThuongHieu.HienThi && !x.ThuongHieu.DaXoa)
            .OrderByDescending(x => loaiDaChon != null
                                    && x.SanPhamLoaiDas.Any(y => y.LoaiDa.TenLoaiDa == loaiDaChon))
            .ThenByDescending(x => x.TenSanPham.Contains(tuKhoa)
                                   || (x.MoTaNgan ?? string.Empty).Contains(tuKhoa))
            .ThenByDescending(x => x.NoiBat)
            .ThenByDescending(x => x.SanPhamMoi)
            .Take(20)
            .AsNoTracking()
            .ToListAsync();
    }

    private static string TaoTraLoiDuPhong(string cauHoi, string? loaiDa)
    {
        var noiDung = $"{cauHoi} {loaiDa}".ToLowerInvariant();
        var goiY = noiDung.Contains("mụn")
            ? "Ưu tiên làm sạch dịu nhẹ, dưỡng ẩm không gây bít tắc và thêm hoạt chất trị mụn từ từ."
            : noiDung.Contains("khô")
                ? "Hãy ưu tiên sản phẩm cấp ẩm, phục hồi hàng rào da và tránh chất tẩy rửa mạnh."
                : noiDung.Contains("dầu")
                    ? "Nên chọn kết cấu mỏng nhẹ, làm sạch vừa đủ và vẫn dưỡng ẩm để cân bằng da."
                    : "Hãy bắt đầu với chu trình cơ bản: làm sạch, dưỡng ẩm và kem chống nắng ban ngày.";

        return $"{goiY} Hãy thử sản phẩm mới trên vùng da nhỏ trong 24–48 giờ. "
               + "Nếu da kích ứng kéo dài, đau, sưng hoặc mụn viêm nặng, bạn nên gặp bác sĩ da liễu.";
    }

    private static string LamSachDinhDangAI(string noiDung) => noiDung
        .Replace("**", string.Empty)
        .Replace("### ", string.Empty)
        .Replace("## ", string.Empty)
        .Replace("# ", string.Empty)
        .Trim();
}
