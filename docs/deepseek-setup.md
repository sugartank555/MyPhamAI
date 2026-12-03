# Cấu hình DeepSeek cho MyPhamAI

Ứng dụng gọi `https://api.deepseek.com/chat/completions` bằng Bearer API key. Khóa bí mật chỉ được đọc từ biến môi trường hoặc .NET User Secrets.

## Môi trường phát triển

Chạy tại thư mục chứa `MyPhamAI.csproj`:

```powershell
dotnet user-secrets set "DEEPSEEK_API_KEY" "API_KEY_CUA_BAN"
```

Ứng dụng mặc định dùng model `deepseek-v4-flash`. Có thể đổi model mà không sửa mã nguồn:

```powershell
dotnet user-secrets set "DeepSeek:Model" "deepseek-v4-pro"
```

Khởi động lại ứng dụng rồi mở `/tu-van-da`. Dòng trạng thái trên khung chat phải hiển thị **DeepSeek AI · Trực tiếp**.

## Môi trường triển khai

Thiết lập biến môi trường `DEEPSEEK_API_KEY` trên hosting rồi khởi động lại ứng dụng. Không lưu API key thật trong `appsettings.json` hoặc Git.

Nếu API hết thời gian phản hồi, sai key hoặc hết số dư, ứng dụng ghi lỗi vào log và dùng câu trả lời chăm sóc da cơ bản thay vì làm hỏng phiên tư vấn.
