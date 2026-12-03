using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MyPhamAI.Hubs;
using MyPhamAI.Interfaces;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public sealed class LiveChatsController : Controller
{
    private readonly ILiveChatService _liveChat;
    private readonly IHubContext<LiveChatHub> _hub;
    private readonly ILogger<LiveChatsController> _logger;

    public LiveChatsController(ILiveChatService liveChat, IHubContext<LiveChatHub> hub, ILogger<LiveChatsController> logger)
    {
        _liveChat = liveChat;
        _hub = hub;
        _logger = logger;
    }

    public async Task<IActionResult> Index() => View(await _liveChat.LayQuanTriAsync());

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var cuoc = await _liveChat.LayChiTietQuanTriAsync(id);
        return cuoc is null ? NotFound() : View(cuoc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        try
        {
            if (!await _liveChat.XoaQuanTriAsync(id))
            {
                TempData["Loi"] = "Cuộc trò chuyện không còn tồn tại hoặc đã được xóa trước đó.";
                return RedirectToAction(nameof(Index));
            }
            await _hub.Clients.Group($"live-chat-{id}").SendAsync("CuocTroChuyenDaXoa", id);
            await _hub.Clients.Group(LiveChatHub.NhomNhanVien).SendAsync("CuocTroChuyenDaXoa", id);
            TempData["ThongBao"] = "Đã xóa cuộc trò chuyện, toàn bộ tin nhắn và ảnh đính kèm.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể xóa Live Chat {LiveChatId}.", id);
            TempData["Loi"] = "Không thể xóa cuộc trò chuyện lúc này. Dữ liệu chưa bị xóa; vui lòng thử lại.";
        }
        return RedirectToAction(nameof(Index));
    }
}
