using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using PayOS;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace MyPhamAI.Services;

public class PayOSPaymentService : IPayOSPaymentService
{
    private readonly ApplicationDbContext _duLieu;
    private readonly ILogger<PayOSPaymentService> _ghiNhatKy;
    private readonly PayOSClient? _payOS;

    public PayOSPaymentService(
        ApplicationDbContext duLieu,
        IConfiguration cauHinh,
        ILogger<PayOSPaymentService> ghiNhatKy)
    {
        _duLieu = duLieu;
        _ghiNhatKy = ghiNhatKy;

        var clientId = LayGiaTri(cauHinh, "PAYOS_CLIENT_ID", "PayOS:ClientId");
        var apiKey = LayGiaTri(cauHinh, "PAYOS_API_KEY", "PayOS:ApiKey");
        var checksumKey = LayGiaTri(cauHinh, "PAYOS_CHECKSUM_KEY", "PayOS:ChecksumKey");

        if (!string.IsNullOrWhiteSpace(clientId)
            && !string.IsNullOrWhiteSpace(apiKey)
            && !string.IsNullOrWhiteSpace(checksumKey))
        {
            _payOS = new PayOSClient(clientId, apiKey, checksumKey);
        }
    }

    public bool DaCauHinh => _payOS is not null;

    public async Task<(string? DuongDanThanhToan, string? Loi)> TaoLienKetThanhToanAsync(
        int nguoiDungId,
        int donHangId,
        string returnUrl,
        string cancelUrl)
    {
        if (_payOS is null)
        {
            return (null, "PayOS chưa được cấu hình. Vui lòng liên hệ quản trị viên.");
        }

        var thanhToan = await _duLieu.ThanhToans
            .Include(x => x.DonHang)
            .Where(x => x.DonHangId == donHangId
                        && x.DonHang.NguoiDungId == nguoiDungId
                        && x.NhaCungCap == "PayOS")
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();
        if (thanhToan is null)
        {
            return (null, "Không tìm thấy giao dịch PayOS của đơn hàng.");
        }

        if (thanhToan.TrangThai == "DaThanhToan")
        {
            return (null, "Đơn hàng này đã được thanh toán.");
        }

        if (thanhToan.TrangThai == "DaHuy")
        {
            thanhToan = new MyPhamAI.Models.ThanhToan
            {
                DonHangId = thanhToan.DonHangId,
                DonHang = thanhToan.DonHang,
                NhaCungCap = "PayOS",
                MaGiaoDich = TaoOrderCode(),
                PhuongThuc = "ChuyenKhoan",
                SoTien = thanhToan.SoTien,
                TrangThai = "ChoThanhToan",
                NgayTao = DateTime.UtcNow
            };
            _duLieu.ThanhToans.Add(thanhToan);
            thanhToan.DonHang.TrangThaiThanhToan = "ChoThanhToan";
            thanhToan.DonHang.NgayCapNhat = DateTime.UtcNow;
        }

        if (!long.TryParse(thanhToan.MaGiaoDich, out var orderCode))
        {
            return (null, "Mã giao dịch PayOS không hợp lệ.");
        }

        if (!string.IsNullOrWhiteSpace(thanhToan.DuongDanThanhToan))
        {
            return (thanhToan.DuongDanThanhToan, null);
        }

        if (thanhToan.SoTien <= 0 || decimal.Truncate(thanhToan.SoTien) != thanhToan.SoTien)
        {
            return (null, "Số tiền thanh toán PayOS không hợp lệ.");
        }

        try
        {
            var yeuCau = new CreatePaymentLinkRequest
            {
                OrderCode = orderCode,
                Amount = decimal.ToInt64(thanhToan.SoTien),
                Description = $"Thanh toan DH{donHangId}",
                ReturnUrl = returnUrl,
                CancelUrl = cancelUrl
            };
            var ketQua = await _payOS.PaymentRequests.CreateAsync(yeuCau);
            thanhToan.DuongDanThanhToan = ketQua.CheckoutUrl;
            await _duLieu.SaveChangesAsync();
            return (ketQua.CheckoutUrl, null);
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(ngoaiLe, "Không thể tạo link PayOS cho đơn hàng {DonHangId}.", donHangId);
            return (null, "Không thể kết nối PayOS lúc này. Vui lòng thử lại sau.");
        }
    }

    public Task<int?> LayDonHangIdAsync(int nguoiDungId, long orderCode) =>
        _duLieu.ThanhToans
            .Where(x => x.NhaCungCap == "PayOS"
                        && x.MaGiaoDich == orderCode.ToString()
                        && x.DonHang.NguoiDungId == nguoiDungId)
            .AsNoTracking()
            .Select(x => (int?)x.DonHangId)
            .FirstOrDefaultAsync();

    public async Task<int?> DanhDauDaHuyAsync(int nguoiDungId, long orderCode)
    {
        var thanhToan = await _duLieu.ThanhToans
            .Include(x => x.DonHang)
            .FirstOrDefaultAsync(x => x.NhaCungCap == "PayOS"
                                      && x.MaGiaoDich == orderCode.ToString()
                                      && x.DonHang.NguoiDungId == nguoiDungId);
        if (thanhToan is null)
        {
            return null;
        }

        if (thanhToan.TrangThai != "DaThanhToan")
        {
            thanhToan.TrangThai = "DaHuy";
            thanhToan.DonHang.TrangThaiThanhToan = "DaHuy";
            thanhToan.DonHang.NgayCapNhat = DateTime.UtcNow;
            await _duLieu.SaveChangesAsync();
        }

        return thanhToan.DonHangId;
    }

    public async Task<(bool HopLe, string? Loi)> XuLyWebhookAsync(Webhook webhook)
    {
        if (_payOS is null)
        {
            return (false, "PayOS chưa được cấu hình.");
        }

        try
        {
            var duLieuDaXacThuc = await _payOS.Webhooks.VerifyAsync(webhook);
            var maGiaoDich = duLieuDaXacThuc.OrderCode.ToString();
            var thanhToan = await _duLieu.ThanhToans
                .Include(x => x.DonHang)
                .FirstOrDefaultAsync(x => x.NhaCungCap == "PayOS" && x.MaGiaoDich == maGiaoDich);

            // PayOS có thể gửi một webhook kiểm tra khi cấu hình URL.
            if (thanhToan is null)
            {
                return (true, null);
            }

            if (duLieuDaXacThuc.Code != "00" || duLieuDaXacThuc.Amount != thanhToan.SoTien)
            {
                _ghiNhatKy.LogWarning(
                    "Webhook PayOS không khớp giao dịch {MaGiaoDich}: code {Code}, amount {Amount}.",
                    maGiaoDich,
                    duLieuDaXacThuc.Code,
                    duLieuDaXacThuc.Amount);
                return (false, "Dữ liệu thanh toán không khớp với đơn hàng.");
            }

            if (thanhToan.TrangThai != "DaThanhToan")
            {
                thanhToan.TrangThai = "DaThanhToan";
                thanhToan.NgayThanhToan = DateTime.UtcNow;
                thanhToan.DonHang.TrangThaiThanhToan =
                    thanhToan.DonHang.TrangThaiDonHang == "DaHuy"
                        ? "ChoHoanTien"
                        : "DaThanhToan";
                thanhToan.DonHang.NgayCapNhat = DateTime.UtcNow;
                await _duLieu.SaveChangesAsync();
            }

            return (true, null);
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogWarning(ngoaiLe, "Webhook PayOS không hợp lệ.");
            return (false, "Webhook PayOS không hợp lệ.");
        }
    }

    private static string? LayGiaTri(IConfiguration cauHinh, string bienMoiTruong, string khoaCauHinh) =>
        Environment.GetEnvironmentVariable(bienMoiTruong)
        ?? cauHinh[bienMoiTruong]
        ?? cauHinh[khoaCauHinh];

    private static string TaoOrderCode() =>
        $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{Random.Shared.Next(10, 99)}";
}
