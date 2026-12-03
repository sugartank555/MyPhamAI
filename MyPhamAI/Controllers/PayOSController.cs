using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyPhamAI.Interfaces;
using PayOS.Models.Webhooks;

namespace MyPhamAI.Controllers;

[ApiController]
[AllowAnonymous]
[Route("thanh-toan/payos")]
public class PayOSController : ControllerBase
{
    private readonly IPayOSPaymentService _payOS;

    public PayOSController(IPayOSPaymentService payOS) => _payOS = payOS;

    [HttpPost("webhook")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Webhook([FromBody] Webhook webhook)
    {
        var ketQua = await _payOS.XuLyWebhookAsync(webhook);
        return ketQua.HopLe
            ? Ok(new { success = true })
            : BadRequest(new { success = false, message = ketQua.Loi });
    }
}
