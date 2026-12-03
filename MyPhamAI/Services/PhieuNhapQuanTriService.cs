using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class PhieuNhapQuanTriService : IPhieuNhapQuanTriService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly ILogger<PhieuNhapQuanTriService> _ghiNhatKy;

    public PhieuNhapQuanTriService(
        ApplicationDbContext duLieu,
        ILogger<PhieuNhapQuanTriService> ghiNhatKy)
    {
        _duLieu = duLieu;
        _ghiNhatKy = ghiNhatKy;
    }

    public Task<List<PhieuNhap>> LayDanhSachAsync() =>
        _duLieu.PhieuNhaps
            .Include(x => x.NhaCungCap)
            .Include(x => x.Kho)
            .Include(x => x.NhanVien)
            .OrderByDescending(x => x.NgayTao)
            .AsNoTracking()
            .ToListAsync();

    public Task<List<NhaCungCap>> LayNhaCungCapsAsync() =>
        _duLieu.NhaCungCaps
            .Where(x => x.DangHoatDong)
            .OrderBy(x => x.TenNhaCungCap)
            .AsNoTracking()
            .ToListAsync();

    public Task<List<Kho>> LayKhosAsync() =>
        _duLieu.Khos
            .Where(x => x.DangHoatDong)
            .OrderBy(x => x.TenKho)
            .AsNoTracking()
            .ToListAsync();

    public Task<List<SanPham>> LaySanPhamsAsync() =>
        _duLieu.SanPhams
            .Where(x => !x.DaXoa && x.TrangThai == "DangBan")
            .OrderBy(x => x.TenSanPham)
            .AsNoTracking()
            .ToListAsync();

    public async Task<string?> TaoAsync(PhieuNhapTaoViewModel duLieu, int nguoiThucHienId)
    {
        var soLo = duLieu.SoLo.Trim();
        if (string.IsNullOrWhiteSpace(soLo))
        {
            return "Vui lòng nhập số lô.";
        }

        if (duLieu.HanSuDung.Date <= DateTime.Today)
        {
            return "Hạn sử dụng phải sau ngày hiện tại.";
        }

        if (duLieu.NgaySanXuat is not null && duLieu.NgaySanXuat.Value.Date > duLieu.HanSuDung.Date)
        {
            return "Ngày sản xuất phải trước hạn sử dụng.";
        }

        try
        {
            var duLieuHopLe = await _duLieu.NhaCungCaps
                    .AnyAsync(x => x.Id == duLieu.NhaCungCapId && x.DangHoatDong)
                && await _duLieu.Khos
                    .AnyAsync(x => x.Id == duLieu.KhoId && x.DangHoatDong)
                && await _duLieu.SanPhams
                    .AnyAsync(x => x.Id == duLieu.SanPhamId && !x.DaXoa);

            if (!duLieuHopLe)
            {
                return "Dữ liệu phiếu nhập không hợp lệ.";
            }

            // EnableRetryOnFailure yêu cầu giao dịch thủ công chạy trong execution
            // strategy để Azure SQL có thể tự thử lại khi tạm thời không khả dụng.
            var chienLuocThuLai = _duLieu.Database.CreateExecutionStrategy();
            return await chienLuocThuLai.ExecuteAsync(async () =>
            {
                await using var giaoDich = await _duLieu.Database.BeginTransactionAsync();

                var lo = await _duLieu.LoSanPhams.FirstOrDefaultAsync(x =>
                    x.SanPhamId == duLieu.SanPhamId && x.SoLo == soLo);

                if (lo is null)
                {
                    lo = new LoSanPham
                    {
                        SanPhamId = duLieu.SanPhamId,
                        NhaCungCapId = duLieu.NhaCungCapId,
                        SoLo = soLo,
                        NgaySanXuat = duLieu.NgaySanXuat?.Date,
                        HanSuDung = duLieu.HanSuDung.Date,
                        GiaNhap = duLieu.DonGiaNhap,
                        SoLuongNhap = duLieu.SoLuong
                    };
                    _duLieu.LoSanPhams.Add(lo);
                    await _duLieu.SaveChangesAsync();
                }
                else
                {
                    if (lo.NhaCungCapId is not null && lo.NhaCungCapId != duLieu.NhaCungCapId)
                    {
                        await giaoDich.RollbackAsync();
                        return "Số lô này đã thuộc nhà cung cấp khác.";
                    }

                    lo.SoLuongNhap += duLieu.SoLuong;
                    lo.GiaNhap = duLieu.DonGiaNhap;
                    lo.HanSuDung = duLieu.HanSuDung.Date;
                }

                var tonKho = await _duLieu.TonKhos.FirstOrDefaultAsync(x =>
                    x.KhoId == duLieu.KhoId && x.LoSanPhamId == lo.Id);
                var soLuongTruoc = tonKho?.SoLuong ?? 0;

                if (tonKho is null)
                {
                    tonKho = new TonKho
                    {
                        KhoId = duLieu.KhoId,
                        LoSanPhamId = lo.Id,
                        SoLuong = duLieu.SoLuong,
                        NgayCapNhat = DateTime.UtcNow
                    };
                    _duLieu.TonKhos.Add(tonKho);
                }
                else
                {
                    tonKho.SoLuong += duLieu.SoLuong;
                    tonKho.NgayCapNhat = DateTime.UtcNow;
                }

                var ngayTao = DateTime.UtcNow;
                var maPhieu = $"PN{ngayTao:yyyyMMddHHmmssfff}";
                var thanhTien = duLieu.SoLuong * duLieu.DonGiaNhap;
                var phieuNhap = new PhieuNhap
                {
                    MaPhieuNhap = maPhieu,
                    NhaCungCapId = duLieu.NhaCungCapId,
                    KhoId = duLieu.KhoId,
                    NhanVienId = nguoiThucHienId,
                    TrangThai = "DaXacNhan",
                    TongTien = thanhTien,
                    GhiChu = duLieu.GhiChu?.Trim(),
                    NgayTao = ngayTao,
                    NgayXacNhan = ngayTao
                };
                _duLieu.PhieuNhaps.Add(phieuNhap);
                await _duLieu.SaveChangesAsync();

                _duLieu.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                {
                    PhieuNhapId = phieuNhap.Id,
                    SanPhamId = duLieu.SanPhamId,
                    LoSanPhamId = lo.Id,
                    SoLuong = duLieu.SoLuong,
                    DonGiaNhap = duLieu.DonGiaNhap,
                    ThanhTien = thanhTien
                });
                _duLieu.LichSuTonKhos.Add(new LichSuTonKho
                {
                    KhoId = duLieu.KhoId,
                    SanPhamId = duLieu.SanPhamId,
                    LoSanPhamId = lo.Id,
                    LoaiGiaoDich = "NhapKho",
                    SoLuongTruoc = soLuongTruoc,
                    SoLuongThayDoi = duLieu.SoLuong,
                    SoLuongSau = soLuongTruoc + duLieu.SoLuong,
                    LoaiChungTu = "PhieuNhap",
                    MaChungTu = maPhieu,
                    NhanVienId = nguoiThucHienId,
                    GhiChu = duLieu.GhiChu?.Trim(),
                    NgayTao = ngayTao
                });

                await _duLieu.SaveChangesAsync();
                await giaoDich.CommitAsync();
                return null;
            });
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(
                ngoaiLe,
                "Không thể tạo phiếu nhập cho sản phẩm {SanPhamId}, kho {KhoId}.",
                duLieu.SanPhamId,
                duLieu.KhoId);

            return "Chưa thể lưu phiếu nhập do kết nối dữ liệu đang bận. Vui lòng thử lại sau ít phút.";
        }
    }
}
