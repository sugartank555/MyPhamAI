using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Hubs;

[Authorize]
public sealed class LiveChatHub : Hub
{
    public const string NhomNhanVien = "live-chat-nhan-vien";
    private readonly ILiveChatService _liveChat;
    private readonly IThongBaoQuanTriService _thongBaoQuanTri;
    public LiveChatHub(ILiveChatService liveChat, IThongBaoQuanTriService thongBaoQuanTri)
    {
        _liveChat = liveChat;
        _thongBaoQuanTri = thongBaoQuanTri;
    }

    public override async Task OnConnectedAsync()
    {
        if (LaNhanVien()) await Groups.AddToGroupAsync(Context.ConnectionId, NhomNhanVien);
        await Groups.AddToGroupAsync(Context.ConnectionId, NhomNguoiDung(LayNguoiDungId()));
        await base.OnConnectedAsync();
    }

    public async Task<LiveChatCuocTroChuyenViewModel> TaoYeuCau(string noiDung)
    {
        if (LaNhanVien()) throw new HubException("Chỉ khách hàng mới có thể tạo yêu cầu tư vấn.");
        var cuoc = await _liveChat.TaoHoacLayAsync(LayNguoiDungId(), noiDung);
        await Groups.AddToGroupAsync(Context.ConnectionId, NhomCuocTroChuyen(cuoc.Id));
        if (cuoc.TrangThai == TrangThaiLiveChat.DangCho)
            await Clients.Group(NhomNhanVien).SendAsync("YeuCauDangChoThayDoi", cuoc);
        return cuoc;
    }

    public async Task<LiveChatCuocTroChuyenViewModel?> LayCuocTroChuyenHienTai()
    {
        if (LaNhanVien()) return null;
        var cuoc = await _liveChat.LayHienTaiCuaKhachAsync(LayNguoiDungId());
        if (cuoc is not null) await Groups.AddToGroupAsync(Context.ConnectionId, NhomCuocTroChuyen(cuoc.Id));
        return cuoc;
    }

    public async Task ThamGia(int cuocTroChuyenId)
    {
        var cuoc = await _liveChat.LayChoNguoiDungAsync(cuocTroChuyenId, LayNguoiDungId(), LaNhanVien());
        if (cuoc is null) throw new HubException("Bạn không có quyền tham gia cuộc trò chuyện này.");
        await Groups.AddToGroupAsync(Context.ConnectionId, NhomCuocTroChuyen(cuocTroChuyenId));
    }

    public async Task<LiveChatCuocTroChuyenViewModel> NhanTuVan(int cuocTroChuyenId)
    {
        KiemTraNhanVien();
        var cuoc = await _liveChat.NhanTuVanAsync(cuocTroChuyenId, LayNguoiDungId())
            ?? throw new HubException("Yêu cầu này đã được nhân viên khác nhận.");
        await Groups.AddToGroupAsync(Context.ConnectionId, NhomCuocTroChuyen(cuoc.Id));
        await Clients.Group(NhomNhanVien).SendAsync("YeuCauDaDuocNhan", cuoc.Id, cuoc.NhanVienPhuTrachId);
        await Clients.Group(NhomNguoiDung(cuoc.KhachHangId)).SendAsync("DaCoNhanVienNhan", cuoc);
        return cuoc;
    }

    public async Task GuiTinNhan(int cuocTroChuyenId, string noiDung)
    {
        var tin = await _liveChat.GuiTinNhanAsync(cuocTroChuyenId, LayNguoiDungId(), LaNhanVien(), noiDung);
        await Clients.Group(NhomCuocTroChuyen(cuocTroChuyenId)).SendAsync("NhanTinNhan", tin);
        if (!LaNhanVien()) await Clients.Group(NhomNhanVien).SendAsync("TinNhanKhachHang", tin);
    }

    public async Task KetThuc(int cuocTroChuyenId)
    {
        KiemTraNhanVien();
        if (!await _liveChat.KetThucAsync(cuocTroChuyenId, LayNguoiDungId()))
            throw new HubException("Không thể kết thúc cuộc trò chuyện này.");
        await Clients.Group(NhomCuocTroChuyen(cuocTroChuyenId)).SendAsync("CuocTroChuyenDaDong", cuocTroChuyenId);
        await Clients.Group(NhomNhanVien).SendAsync("CuocTroChuyenDaDong", cuocTroChuyenId);
    }

    public Task<ThongBaoQuanTriViewModel> LayThongBaoQuanTri()
    {
        KiemTraNhanVien();
        return _thongBaoQuanTri.LayAsync(Context.User!.IsInRole("QuanTriVien"));
    }

    private int LayNguoiDungId() => int.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool LaNhanVien() => Context.User!.IsInRole("NhanVien") || Context.User.IsInRole("QuanTriVien");
    private void KiemTraNhanVien() { if (!LaNhanVien()) throw new HubException("Chức năng này chỉ dành cho nhân viên."); }
    private static string NhomCuocTroChuyen(int id) => $"live-chat-{id}";
    private static string NhomNguoiDung(int id) => $"live-chat-user-{id}";
}
