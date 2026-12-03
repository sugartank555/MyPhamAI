# Kiểm thử Bảng 3.3

Chạy tại thư mục gốc của repository bằng PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\test-bang-3-3.ps1
```

Chụp bảng kết quả hiển thị ở cuối cửa sổ. Tên KT01–KT16 tương ứng Bảng 3.3.
Muốn hiện dữ liệu và kết quả assertion của từng trường hợp:

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\test-bang-3-3.ps1 -ChiTiet
```

File kết quả thực được ghi vào `artifacts/bang-3-3/`: `bang-3-3.trx`,
`test-run.log` và `ket-qua.txt`. Nếu test lỗi, script giữ trạng thái Failed và trả exit code khác 0;
không dùng kết quả cũ khi build thất bại. Có thể mở project test trong Visual Studio/Test Explorer.

## Phạm vi minh chứng

Mỗi test khởi tạo SQLite in-memory riêng, bật quan hệ và giao dịch thật, gọi code sản phẩm
qua project reference; không chạy Program.cs, không đọc cấu hình ứng dụng, không truy cập Azure.
SQLite chưa chứng minh các hành vi riêng của SQL Server hoặc giao dịch đồng thời.

| Mã | Nội dung được kiểm tra tự động |
|---|---|
| KT01 | Controller đăng nhập, kiểm tra mật khẩu thật, phát hành cookie và giải mã để kiểm tra ID/vai trò |
| KT02 | Sai mật khẩu: trả biểu mẫu có lỗi, không phát hành cookie |
| KT03 | Middleware phân quyền áp dụng role lấy từ controller Admin, chặn danh tính KhachHang giả lập; không phải toàn bộ đường dẫn admin |
| KT04 | Thêm 2 rồi cập nhật 3 sản phẩm, đơn giá 100000, thành tiền 300000 |
| KT05 | Tạo đơn COD 2 sản phẩm, kiểm tra dữ liệu lưu, địa chỉ, thanh toán và xóa giỏ |
| KT06 | Mã không tồn tại bị từ chối, tiền giảm bằng 0 |
| KT07 | Webhook PayOS tạo cục bộ: chữ ký sai, số tiền sai, chữ ký đúng và gửi lặp; dùng SDK xác minh thật, không tạo link/chuyển tiền thật |
| KT08 | Nhập 5 trên tồn 10: tồn thành 15, phiếu xác nhận, chi tiết và lịch sử |
| KT09 | Xuất 11 trên tồn 10 bị từ chối, không lưu phiếu hay biến động |
| KT10 | Xuất cùng đơn hai lần tuần tự: chỉ lần đầu giảm tồn; chưa bao quát tạo phiếu nhập lặp hoặc yêu cầu đồng thời |
| KT11 | HTTP DeepSeek mô phỏng trả bộ lọc; service/controller thật phân tích và truy vấn, loại sản phẩm sai giá/tên/đã xóa |
| KT12 | Kiểm tra prompt yêu cầu hỏi bổ sung, lưu và trả câu hỏi do HTTP giả lập cung cấp; chưa đánh giá hành vi mô hình AI thật |
| KT13 | HTTP 503 giả lập: bật cờ trả lời dự phòng, tra cứu và giỏ hàng vẫn dùng được; chưa kiểm tra thông báo hiển thị trong trình duyệt |
| KT14 | Tra cứu mã hợp lệ và API báo hiệu lưu TimThay; chưa nhận dạng ảnh camera hay quan sát LED xanh |
| KT15 | Mã không tồn tại trả 404, API báo hiệu lưu KhongTimThay, tồn không đổi; chưa quan sát LED đỏ |
| KT16 | Không có ESP32 polling: trạng thái offline, API tra cứu vẫn hoạt động, tồn không đổi; chưa thử rút mạng thiết bị thật |

Các test trực tiếp controller không chạy bộ lọc antiforgery/model binding và không render giao diện.
KT03 dùng pipeline middleware riêng để xác minh quy tắc role, không khởi động toàn bộ ứng dụng.
KT14–KT15 gọi riêng API tra cứu và báo hiệu như hai yêu cầu; chưa kiểm tra JavaScript kết nối hai bước.

## Cách ghi trong báo cáo

Chú thích ảnh gợi ý:
“Kết quả kiểm thử tự động các trường hợp KT01–KT16 trên cơ sở dữ liệu SQLite tạm;
dịch vụ PayOS, DeepSeek và kết nối thiết bị được mô phỏng trong phạm vi kiểm thử.”

Điều chỉnh cột kết quả thực tế của Bảng 3.3 theo đúng phạm vi ở trên. Các khẳng định
“thanh toán PayOS thực tế”, “AI tự hỏi bổ sung”, “LED xanh/đỏ” hoặc “giao diện vẫn hiển thị”
cần ảnh/video hoặc log thử nghiệm tích hợp thật bổ sung. Không dùng 16 Passed để khẳng định
đã kiểm thử đầy đủ cả giao diện, chất lượng AI và phần cứng.

Yêu cầu: .NET SDK 8 trở lên, runtime .NET 8 và các gói NuGet của project.
Script ưu tiên cache NuGet trên máy, rồi mới thử nuget.org nếu thiếu gói.
