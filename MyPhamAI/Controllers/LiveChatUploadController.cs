using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Hubs;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Controllers;

[Authorize]
[Route("live-chat")]
public sealed class LiveChatUploadController : Controller
{
    private readonly ILiveChatService _liveChat;
    private readonly IHubContext<LiveChatHub> _hub;
    private readonly ApplicationDbContext _duLieu;
    private readonly IWebHostEnvironment _moiTruong;

    public LiveChatUploadController(ILiveChatService liveChat, IHubContext<LiveChatHub> hub,
        ApplicationDbContext duLieu, IWebHostEnvironment moiTruong)
    {
        _liveChat = liveChat;
        _hub = hub;
        _duLieu = duLieu;
        _moiTruong = moiTruong;
    }

    [HttpPost("upload-image")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("live-chat-upload")]
    [RequestSizeLimit(110L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 110L * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(int? cuocTroChuyenId, IFormFile? anhGoc, IFormFile? anhThuNho)
    {
        if (anhGoc is null || anhThuNho is null)
            return BadRequest(new { loi = "Hãy chọn một ảnh hợp lệ." });

        var nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var laNhanVien = User.IsInRole("NhanVien") || User.IsInRole("QuanTriVien");
        try
        {
            var ketQua = await _liveChat.GuiAnhAsync(cuocTroChuyenId, nguoiDungId, laNhanVien, anhGoc, anhThuNho);
            var id = ketQua.CuocTroChuyen.Id;
            await _hub.Clients.Group($"live-chat-{id}").SendAsync("NhanTinNhan", ketQua.TinNhan);

            if (!laNhanVien)
            {
                if (ketQua.CuocTroChuyen.TrangThai == TrangThaiLiveChat.DangCho)
                    await _hub.Clients.Group(LiveChatHub.NhomNhanVien).SendAsync("YeuCauDangChoThayDoi", ketQua.CuocTroChuyen);
                await _hub.Clients.Group(LiveChatHub.NhomNhanVien).SendAsync("TinNhanKhachHang", ketQua.TinNhan);
            }

            return Json(new { ketQua.TinNhan, ketQua.CuocTroChuyen });
        }
        catch (Exception ex) when (ex is ArgumentException or HubException)
        {
            return BadRequest(new { loi = ex.Message });
        }
    }

    [HttpGet("download-image/{id:int}")]
    [Authorize(Roles = "NhanVien,QuanTriVien")]
    public async Task<IActionResult> DownloadImage(int id)
    {
        var anh = await _duLieu.AnhTinNhans.AsNoTracking()
            .Include(x => x.TinNhan).ThenInclude(x => x.CuocTroChuyen)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (anh is null) return NotFound();

        var nguoiDungId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!User.IsInRole("QuanTriVien") && anh.TinNhan.CuocTroChuyen.NhanVienPhuTrachId != nguoiDungId)
            return Forbid();

        var thuMucGoc = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, "uploads", "live-chat"));
        var duongDanTuongDoi = anh.DuongDanGoc.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var duongDanVatLy = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, duongDanTuongDoi));
        if (!duongDanVatLy.StartsWith(thuMucGoc + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !System.IO.File.Exists(duongDanVatLy)) return NotFound();

        return PhysicalFile(duongDanVatLy, anh.LoaiNoiDung, anh.TenTepGoc, enableRangeProcessing: true);
    }
}
