# Cấu hình thanh toán PayOS

Ứng dụng đọc ba khóa bí mật từ biến môi trường hoặc .NET User Secrets. Không lưu khóa thật trong `appsettings.json` hay Git.

## Môi trường phát triển

Chạy trong thư mục chứa `MyPhamAI.csproj`:

```powershell
dotnet user-secrets set "PAYOS_CLIENT_ID" "CLIENT_ID_CUA_BAN"
dotnet user-secrets set "PAYOS_API_KEY" "API_KEY_CUA_BAN"
dotnet user-secrets set "PAYOS_CHECKSUM_KEY" "CHECKSUM_KEY_CUA_BAN"
```

Khởi động lại ứng dụng. Tùy chọn **Chuyển khoản qua PayOS** trên trang đặt hàng sẽ được bật.

## Webhook

Trong kênh thanh toán PayOS, cấu hình URL webhook công khai dùng HTTPS:

```text
https://ten-mien-cua-ban/thanh-toan/payos/webhook
```

Endpoint này xác thực chữ ký bằng checksum key, đối chiếu mã giao dịch và số tiền rồi mới đánh dấu đơn hàng đã thanh toán. URL quay lại từ trình duyệt không được dùng để xác nhận thanh toán.

## Môi trường triển khai

Thiết lập các biến môi trường sau trong máy chủ/hosting và khởi động lại ứng dụng:

```text
PAYOS_CLIENT_ID
PAYOS_API_KEY
PAYOS_CHECKSUM_KEY
```
