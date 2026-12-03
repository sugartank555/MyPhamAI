using PayOS.Models.Webhooks;

namespace MyPhamAI.Interfaces;

public interface IPayOSPaymentService
{
    bool DaCauHinh { get; }

    Task<(string? DuongDanThanhToan, string? Loi)> TaoLienKetThanhToanAsync(
        int nguoiDungId,
        int donHangId,
        string returnUrl,
        string cancelUrl);

    Task<int?> LayDonHangIdAsync(int nguoiDungId, long orderCode);

    Task<int?> DanhDauDaHuyAsync(int nguoiDungId, long orderCode);

    Task<(bool HopLe, string? Loi)> XuLyWebhookAsync(Webhook webhook);
}
