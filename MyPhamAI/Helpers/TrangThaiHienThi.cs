namespace MyPhamAI.Helpers;

public static class TrangThaiHienThi
{
    public static string TenDonHang(string? trangThai) => trangThai switch
    {
        "ChoXacNhan" => "Chờ xác nhận",
        "DaXacNhan" => "Đã xác nhận",
        "DangGiao" => "Đang giao hàng",
        "DaGiao" => "Đã giao hàng",
        "DaHuy" => "Đã hủy",
        _ => trangThai ?? "Chưa xác định"
    };

    public static string LopDonHang(string? trangThai) => trangThai switch
    {
        "ChoXacNhan" => "status--pending",
        "DaXacNhan" => "status--confirmed",
        "DangGiao" => "status--shipping",
        "DaGiao" => "status--success",
        "DaHuy" => "status--danger",
        _ => "status--neutral"
    };

    public static string TenPhuongThuc(string? phuongThuc) => phuongThuc?.ToUpperInvariant() switch
    {
        "COD" => "Tiền mặt khi nhận hàng (COD)",
        "PAYOS" => "Chuyển khoản qua PayOS",
        _ => phuongThuc ?? "Chưa xác định"
    };

    public static string TenThanhToan(string? trangThai, string? phuongThuc) => trangThai switch
    {
        "DaThanhToan" => "Đã thanh toán",
        "ChoHoanTien" => "Chờ hoàn tiền",
        "DaHoanTien" => "Đã hoàn tiền",
        "DaHuy" => phuongThuc?.ToUpperInvariant() == "PAYOS"
            ? "Giao dịch đã hủy"
            : "Không thu tiền",
        "ChoThanhToan" when phuongThuc?.ToUpperInvariant() == "COD" => "Thu tiền khi giao hàng",
        "ChoThanhToan" when phuongThuc?.ToUpperInvariant() == "PAYOS" => "Chờ chuyển khoản",
        "ChoThanhToan" => "Chờ thanh toán",
        _ => trangThai ?? "Chưa xác định"
    };

    public static string LopThanhToan(string? trangThai, string? phuongThuc) => trangThai switch
    {
        "DaThanhToan" => "status--success",
        "ChoHoanTien" => "status--refund",
        "DaHoanTien" => "status--confirmed",
        "DaHuy" => "status--danger",
        "ChoThanhToan" when phuongThuc?.ToUpperInvariant() == "COD" => "status--cod",
        "ChoThanhToan" => "status--pending",
        _ => "status--neutral"
    };
}
