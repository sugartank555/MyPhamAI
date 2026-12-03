using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using MyPhamAI.Data;
using MyPhamAI.Hubs;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public sealed class LiveChatService : ILiveChatService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly ILiveChatImageStorage _luuAnh;

    public LiveChatService(ApplicationDbContext duLieu, ILiveChatImageStorage luuAnh)
    {
        _duLieu = duLieu;
        _luuAnh = luuAnh;
    }

    public async Task<LiveChatCuocTroChuyenViewModel> TaoHoacLayAsync(int khachHangId, string noiDung)
    {
        noiDung = ChuanHoaNoiDung(noiDung);
        var cuocTroChuyen = await _duLieu.CuocTroChuyens
            .Include(x => x.NguoiDung).Include(x => x.NhanVienPhuTrach)
            .Include(x => x.TinNhans).ThenInclude(x => x.NguoiGui)
            .Where(x => x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen
                     && x.NguoiDungId == khachHangId
                     && (x.TrangThai == TrangThaiLiveChat.DangCho || x.TrangThai == TrangThaiLiveChat.DangHoatDong))
            .OrderByDescending(x => x.NgayTao)
            .FirstOrDefaultAsync();

        if (cuocTroChuyen is null)
        {
            cuocTroChuyen = new CuocTroChuyen
            {
                NguoiDungId = khachHangId,
                Loai = LoaiCuocTroChuyen.HoTroTrucTuyen,
                TrangThai = TrangThaiLiveChat.DangCho,
                TieuDe = noiDung.Length > 80 ? noiDung[..80] : noiDung,
                NgayTao = DateTime.UtcNow
            };
            _duLieu.CuocTroChuyens.Add(cuocTroChuyen);
        }

        var tinNhan = new TinNhan
        {
            NguoiGuiId = khachHangId,
            VaiTroNguoiGui = "KhachHang",
            NoiDung = noiDung,
            NgayTao = DateTime.UtcNow
        };
        cuocTroChuyen.TinNhans.Add(tinNhan);
        cuocTroChuyen.NgayCapNhat = tinNhan.NgayTao;
        await _duLieu.SaveChangesAsync();
        return (await LayDayDuAsync(cuocTroChuyen.Id))!;
    }

    public async Task<LiveChatCuocTroChuyenViewModel?> LayChoNguoiDungAsync(int id, int nguoiDungId, bool laNhanVien)
    {
        var query = QueryDayDu().Where(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen);
        query = laNhanVien
            ? query.Where(x => x.NhanVienPhuTrachId == nguoiDungId)
            : query.Where(x => x.NguoiDungId == nguoiDungId);
        return Chuyen(await query.AsNoTracking().FirstOrDefaultAsync());
    }

    public async Task<LiveChatCuocTroChuyenViewModel?> LayHienTaiCuaKhachAsync(int khachHangId) =>
        Chuyen(await QueryDayDu().AsNoTracking()
            .Where(x => x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen
                     && x.NguoiDungId == khachHangId
                     && x.TrangThai != TrangThaiLiveChat.DaDong)
            .OrderByDescending(x => x.NgayTao).FirstOrDefaultAsync());

    public async Task<LiveChatNhanVienViewModel> LayDanhSachNhanVienAsync(int nhanVienId)
    {
        var ds = await QueryDayDu().AsNoTracking()
            .Where(x => x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen
                     && (x.TrangThai == TrangThaiLiveChat.DangCho
                         || (x.TrangThai == TrangThaiLiveChat.DangHoatDong && x.NhanVienPhuTrachId == nhanVienId)))
            .OrderBy(x => x.NgayTao).ToListAsync();
        return new LiveChatNhanVienViewModel
        {
            DangCho = ds.Where(x => x.TrangThai == TrangThaiLiveChat.DangCho).Select(x => Chuyen(x)!).ToList(),
            CuaToi = ds.Where(x => x.TrangThai == TrangThaiLiveChat.DangHoatDong).Select(x => Chuyen(x)!).ToList()
        };
    }

    public async Task<LiveChatCuocTroChuyenViewModel?> NhanTuVanAsync(int id, int nhanVienId)
    {
        var lucNhan = DateTime.UtcNow;
        var soDong = await _duLieu.CuocTroChuyens
            .Where(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen
                     && x.TrangThai == TrangThaiLiveChat.DangCho && x.NhanVienPhuTrachId == null)
            .ExecuteUpdateAsync(capNhat => capNhat
                .SetProperty(x => x.NhanVienPhuTrachId, nhanVienId)
                .SetProperty(x => x.TrangThai, TrangThaiLiveChat.DangHoatDong)
                .SetProperty(x => x.NgayNhan, lucNhan)
                .SetProperty(x => x.NgayCapNhat, lucNhan));
        return soDong == 1 ? await LayDayDuAsync(id) : null;
    }

    public async Task<LiveChatTinNhanViewModel> GuiTinNhanAsync(int id, int nguoiGuiId, bool laNhanVien, string noiDung)
    {
        noiDung = ChuanHoaNoiDung(noiDung);
        var cuoc = await _duLieu.CuocTroChuyens.FirstOrDefaultAsync(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen);
        if (cuoc is null || cuoc.TrangThai == TrangThaiLiveChat.DaDong
            || (laNhanVien && (cuoc.TrangThai != TrangThaiLiveChat.DangHoatDong || cuoc.NhanVienPhuTrachId != nguoiGuiId))
            || (!laNhanVien && cuoc.NguoiDungId != nguoiGuiId))
            throw new HubException("Bạn không có quyền gửi tin nhắn trong cuộc trò chuyện này.");

        var nguoiGui = await _duLieu.NguoiDungs.AsNoTracking().FirstAsync(x => x.Id == nguoiGuiId);
        var tin = new TinNhan { CuocTroChuyenId = id, NguoiGuiId = nguoiGuiId, VaiTroNguoiGui = laNhanVien ? "NhanVien" : "KhachHang", NoiDung = noiDung, NgayTao = DateTime.UtcNow };
        _duLieu.TinNhans.Add(tin);
        cuoc.NgayCapNhat = tin.NgayTao;
        await _duLieu.SaveChangesAsync();
        return ChuyenTin(tin, nguoiGui);
    }

    public async Task<LiveChatGuiAnhKetQua> GuiAnhAsync(int? id, int nguoiGuiId, bool laNhanVien, IFormFile anhGoc, IFormFile anhThuNho)
    {
        CuocTroChuyen? cuoc;
        if (id is > 0)
        {
            cuoc = await _duLieu.CuocTroChuyens.FirstOrDefaultAsync(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen);
        }
        else if (!laNhanVien)
        {
            cuoc = await _duLieu.CuocTroChuyens
                .Where(x => x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen && x.NguoiDungId == nguoiGuiId
                         && (x.TrangThai == TrangThaiLiveChat.DangCho || x.TrangThai == TrangThaiLiveChat.DangHoatDong))
                .OrderByDescending(x => x.NgayTao).FirstOrDefaultAsync();
            if (cuoc is null)
            {
                cuoc = new CuocTroChuyen { NguoiDungId = nguoiGuiId, Loai = LoaiCuocTroChuyen.HoTroTrucTuyen,
                    TrangThai = TrangThaiLiveChat.DangCho, TieuDe = "Khách gửi hình ảnh", NgayTao = DateTime.UtcNow };
                _duLieu.CuocTroChuyens.Add(cuoc);
            }
        }
        else
        {
            throw new HubException("Nhân viên phải chọn cuộc trò chuyện trước khi gửi ảnh.");
        }

        if (cuoc is null || cuoc.TrangThai == TrangThaiLiveChat.DaDong
            || (laNhanVien && (cuoc.TrangThai != TrangThaiLiveChat.DangHoatDong || cuoc.NhanVienPhuTrachId != nguoiGuiId))
            || (!laNhanVien && cuoc.NguoiDungId != nguoiGuiId))
            throw new HubException("Bạn không có quyền gửi ảnh trong cuộc trò chuyện này.");

        var anhDaLuu = await _luuAnh.LuuAsync(anhGoc, anhThuNho);
        try
        {
            var nguoiGui = await _duLieu.NguoiDungs.AsNoTracking().FirstAsync(x => x.Id == nguoiGuiId);
            var tin = new TinNhan
            {
                CuocTroChuyen = cuoc, NguoiGuiId = nguoiGuiId, VaiTroNguoiGui = laNhanVien ? "NhanVien" : "KhachHang",
                NoiDung = "[Hình ảnh]", NgayTao = DateTime.UtcNow,
                Anh = new AnhTinNhan { TenTepGoc = anhDaLuu.TenTepGoc, LoaiNoiDung = anhDaLuu.LoaiNoiDung,
                    DungLuong = anhDaLuu.DungLuong, DuongDanGoc = anhDaLuu.DuongDanGoc,
                    DuongDanThumbnail = anhDaLuu.DuongDanThumbnail, NgayTao = DateTime.UtcNow }
            };
            _duLieu.TinNhans.Add(tin);
            cuoc.NgayCapNhat = tin.NgayTao;
            await _duLieu.SaveChangesAsync();
            return new LiveChatGuiAnhKetQua { TinNhan = ChuyenTin(tin, nguoiGui), CuocTroChuyen = (await LayDayDuAsync(cuoc.Id))! };
        }
        catch
        {
            await _luuAnh.XoaAsync(anhDaLuu);
            throw;
        }
    }

    public async Task<bool> KetThucAsync(int id, int nhanVienId)
    {
        var lucDong = DateTime.UtcNow;
        return await _duLieu.CuocTroChuyens
            .Where(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen
                     && x.TrangThai == TrangThaiLiveChat.DangHoatDong && x.NhanVienPhuTrachId == nhanVienId)
            .ExecuteUpdateAsync(capNhat => capNhat.SetProperty(x => x.TrangThai, TrangThaiLiveChat.DaDong)
                .SetProperty(x => x.NgayDong, lucDong).SetProperty(x => x.NgayCapNhat, lucDong)) == 1;
    }

    public async Task<LiveChatQuanTriViewModel> LayQuanTriAsync()
    {
        var danhSach = await QueryDayDu().AsNoTracking()
            .Where(x => x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen)
            .OrderByDescending(x => x.NgayCapNhat ?? x.NgayTao)
            .Take(200)
            .ToListAsync();
        var daChuyen = danhSach.Select(x => Chuyen(x)!).ToList();
        return new LiveChatQuanTriViewModel
        {
            DangCho = daChuyen.Where(x => x.TrangThai == TrangThaiLiveChat.DangCho).ToList(),
            DangTuVan = daChuyen.Where(x => x.TrangThai == TrangThaiLiveChat.DangHoatDong).ToList(),
            DaGiaiQuyet = daChuyen.Where(x => x.TrangThai == TrangThaiLiveChat.DaDong).Take(20).ToList(),
            LichSu = daChuyen
        };
    }

    public async Task<LiveChatCuocTroChuyenViewModel?> LayChiTietQuanTriAsync(int id) =>
        Chuyen(await QueryDayDu().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen));

    public async Task<bool> XoaQuanTriAsync(int id)
    {
        var chienLuoc = _duLieu.Database.CreateExecutionStrategy();
        var daTimThay = false;
        await chienLuoc.ExecuteAsync(async () =>
        {
            _duLieu.ChangeTracker.Clear();
            await using var giaoDich = await _duLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var cuoc = await _duLieu.CuocTroChuyens
                .Include(x => x.TinNhans).ThenInclude(x => x.Anh)
                .FirstOrDefaultAsync(x => x.Id == id && x.Loai == LoaiCuocTroChuyen.HoTroTrucTuyen);
            if (cuoc is null) return;
            daTimThay = true;

            cuoc.TrangThai = TrangThaiLiveChat.DaDong;
            cuoc.NgayDong ??= DateTime.UtcNow;
            await _duLieu.SaveChangesAsync();

            var anhDinhKems = cuoc.TinNhans.Where(x => x.Anh is not null).Select(x => x.Anh!).ToList();
            foreach (var anh in anhDinhKems)
            {
                await _luuAnh.XoaAsync(new LiveChatStoredImage(
                    anh.TenTepGoc, anh.LoaiNoiDung, anh.DungLuong, anh.DuongDanGoc, anh.DuongDanThumbnail));
            }

            if (anhDinhKems.Count > 0)
            {
                _duLieu.AnhTinNhans.RemoveRange(anhDinhKems);
                await _duLieu.SaveChangesAsync();
            }
            if (cuoc.TinNhans.Count > 0)
            {
                _duLieu.TinNhans.RemoveRange(cuoc.TinNhans);
                await _duLieu.SaveChangesAsync();
            }
            _duLieu.CuocTroChuyens.Remove(cuoc);
            await _duLieu.SaveChangesAsync();
            await giaoDich.CommitAsync();
        });
        return daTimThay;
    }

    private IQueryable<CuocTroChuyen> QueryDayDu() => _duLieu.CuocTroChuyens
        .Include(x => x.NguoiDung).Include(x => x.NhanVienPhuTrach)
        .Include(x => x.TinNhans).ThenInclude(x => x.NguoiGui)
        .Include(x => x.TinNhans).ThenInclude(x => x.Anh);

    private async Task<LiveChatCuocTroChuyenViewModel?> LayDayDuAsync(int id) =>
        Chuyen(await QueryDayDu().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id));

    private static LiveChatCuocTroChuyenViewModel? Chuyen(CuocTroChuyen? x) => x is null ? null : new()
    {
        Id = x.Id, KhachHangId = x.NguoiDungId!.Value, NhanVienPhuTrachId = x.NhanVienPhuTrachId,
        TenKhachHang = x.NguoiDung?.HoTen ?? x.NguoiDung?.TenDangNhap ?? "Khách hàng",
        TenNhanVien = x.NhanVienPhuTrach?.HoTen ?? x.NhanVienPhuTrach?.TenDangNhap,
        TrangThai = x.TrangThai, NgayTao = x.NgayTao, NgayNhan = x.NgayNhan,
        TinNhans = x.TinNhans.OrderBy(t => t.NgayTao).Select(t => ChuyenTin(t, t.NguoiGui)).ToList()
    };

    private static LiveChatTinNhanViewModel ChuyenTin(TinNhan x, NguoiDung? nguoiGui) => new()
    {
        Id = x.Id, CuocTroChuyenId = x.CuocTroChuyenId, NguoiGuiId = x.NguoiGuiId,
        VaiTroNguoiGui = x.VaiTroNguoiGui, TenNguoiGui = nguoiGui?.HoTen ?? nguoiGui?.TenDangNhap ?? x.VaiTroNguoiGui,
        NoiDung = x.NoiDung, NgayTao = x.NgayTao,
        Anh = x.Anh is null ? null : new LiveChatAnhViewModel { Id = x.Anh.Id, TenTepGoc = x.Anh.TenTepGoc,
            LoaiNoiDung = x.Anh.LoaiNoiDung, DungLuong = x.Anh.DungLuong,
            DuongDanGoc = x.Anh.DuongDanGoc, DuongDanThumbnail = x.Anh.DuongDanThumbnail }
    };

    private static string ChuanHoaNoiDung(string noiDung)
    {
        noiDung = noiDung?.Trim() ?? string.Empty;
        if (noiDung.Length is < 1 or > 2000) throw new HubException("Tin nhắn phải có từ 1 đến 2.000 ký tự.");
        return noiDung;
    }
}
