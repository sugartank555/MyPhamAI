using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;

namespace MyPhamAI.Areas.Staff.Controllers;

[Area("Staff")]
[Authorize(Roles = "NhanVien,QuanTriVien")]
public sealed class LiveChatController : Controller
{
    private readonly ILiveChatService _liveChat;
    public LiveChatController(ILiveChatService liveChat) => _liveChat = liveChat;
    public async Task<IActionResult> Index() => View(await _liveChat.LayDanhSachNhanVienAsync(
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)));
}
