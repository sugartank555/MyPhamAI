namespace MyPhamAI.ViewModels;

public class DuBaoTonKhoTrangViewModel
{
    public int SoNgayDuBao { get; set; } = 30;
    public DateTime? NgayChayGanNhat { get; set; }
    public string? PhanTichAI { get; set; }
    public List<DuBaoTonKhoDongViewModel> KetQuas { get; set; } = [];

    public int SoCanNhap => KetQuas.Count(x => x.SoLuongDeXuatNhap > 0);
    public int SoCanhBaoCao => KetQuas.Count(x => x.MucDoCanhBao is "KhanCap" or "Cao");
    public int TongDeXuatNhap => KetQuas.Sum(x => x.SoLuongDeXuatNhap);
}

public class DuBaoTonKhoDongViewModel
{
    public int SanPhamId { get; set; }
    public string MaSanPham { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public int TonHienTai { get; set; }
    public decimal BanTrungBinhNgay { get; set; }
    public decimal NhuCauDuBao { get; set; }
    public int TonAnToan { get; set; }
    public int SoLuongDeXuatNhap { get; set; }
    public decimal? SoNgayConHang { get; set; }
    public string MucDoCanhBao { get; set; } = "BinhThuong";
    public int DoTinCay { get; set; }
    public DateTime NgayDuBao { get; set; }
}
