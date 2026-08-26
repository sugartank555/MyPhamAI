# Cấu hình phát triển cục bộ

Không lưu chuỗi kết nối, mật khẩu quản trị, khóa AI hoặc thông tin PayOS trong `appsettings.json` hay mã nguồn.

Tại thư mục `MyPhamAI`, cấu hình User Secrets một lần:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=MyPhamAIDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "TaiKhoanQuanTri:TenDangNhap" "quantri"
dotnet user-secrets set "TaiKhoanQuanTri:Email" "quantri@example.local"
dotnet user-secrets set "TaiKhoanQuanTri:MatKhau" "MatKhauManhCuaBan123"
```

Sau đó chạy:

```powershell
dotnet run
```

Khi ứng dụng khởi chạy lần đầu, migrations hiện có được áp dụng và tài khoản quản trị được tạo từ User Secrets. Không dùng các giá trị ví dụ ở trên cho môi trường thật.

Trên Azure, đặt các khóa tương ứng trong App Service Application Settings bằng tên `ConnectionStrings__DefaultConnection`, `TaiKhoanQuanTri__TenDangNhap`, `TaiKhoanQuanTri__Email` và `TaiKhoanQuanTri__MatKhau`.
