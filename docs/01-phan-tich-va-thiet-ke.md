# Phân tích và thiết kế hệ thống MyPhamAI

## 1. Mục tiêu và phạm vi

MyPhamAI là website bán mỹ phẩm dùng ASP.NET Core 8 MVC và SQL Server. Hệ thống phục vụ khách chưa đăng nhập, khách hàng, nhân viên và quản trị viên. Phạm vi cốt lõi gồm thương mại điện tử, quản lý kho theo lô và hạn dùng, quét mã vạch, ba chức năng AI, thanh toán COD/PayOS và triển khai Azure.

"IoT" trong phạm vi đồ án được hiện thực bằng thiết bị quét mã vạch hoặc camera điện thoại gửi mã đã quét về website. Hệ thống không phụ thuộc vào cảm biến hay phần cứng IoT riêng; điều này giữ đề tài khả thi và vẫn có luồng kết nối thiết bị - hệ thống quản lý.

Các chức năng ngoài phạm vi hiện tại: chẩn đoán bệnh da, tự động tạo thông tin sản phẩm bằng AI, tự động xác nhận thanh toán chỉ dựa vào trang quay về, và lưu khóa bí mật trong mã nguồn.

## 2. Kiến trúc đề xuất

Ứng dụng giữ mô hình ASP.NET Core MVC theo ba lớp rõ ràng:

```text
Razor Views / JavaScript
        |
Controllers (xác thực, kiểm tra đầu vào, HTTP result)
        |
Application Services (nghiệp vụ, transaction, logging)
        |
EF Core DbContext / external adapters (SQL Server, PayOS, AI, barcode)
```

- `Controllers` không trực tiếp chứa quy tắc nghiệp vụ hoặc thao tác kho phức tạp.
- `Services` được đăng ký qua interface và sử dụng bất đồng bộ.
- `ApplicationDbContext` quản lý persistence; các giao dịch nhập/xuất, hủy đơn và kiểm kê phải chạy trong transaction.
- `NguoiDung` quản lý tài khoản, mật khẩu được băm bằng `PasswordHasher`, và vai trò `KhachHang`, `NhanVien`, `QuanTriVien`. Cookie authentication cùng `[Authorize]` kiểm tra mọi quyền ở server.
- `Areas/Admin` và `Areas/Staff` là hai khu vực riêng. Giao diện khách nằm ngoài `Areas`.
- Các khóa cấu hình AI, PayOS, chuỗi kết nối lấy từ User Secrets khi phát triển và Application Settings/Key Vault khi triển khai.

### Cấu trúc thư mục đích

```text
MyPhamAI/
  Areas/
    Admin/{Controllers,Views,ViewModels}
    Staff/{Controllers,Views,ViewModels}
  Controllers/
  Data/{ApplicationDbContext,SeedData,Migrations}
  Interfaces/
  Models/
  Services/
    AI/
    Inventory/
    Payments/
  ViewModels/
  Middleware/
  Helpers/
  Views/
  wwwroot/
  docs/
```

## 3. Tác nhân và Use Case

| Tác nhân | Use Case chính |
|---|---|
| Khách vãng lai | Xem/tìm/lọc sản phẩm, AI Search, đăng ký, đăng nhập |
| Customer | Giỏ hàng, địa chỉ, yêu thích, mã giảm giá, đặt hàng, COD/PayOS, theo dõi/hủy đơn, đánh giá, AI chatbot |
| Staff | Xác nhận và xử lý đơn, nhập kho, xuất kho, kiểm kê, quét mã vạch, xem tồn/lịch sử kho |
| Admin | Quản lý dữ liệu danh mục/sản phẩm/nhãn hiệu/người dùng/kho, khuyến mãi/nội dung, báo cáo và dự báo tồn kho |
| PayOS | Tạo liên kết thanh toán và gửi webhook đã xác minh |
| Dịch vụ AI | Phân tích ý định tìm kiếm, tạo trả lời dựa trên dữ liệu thực, dự báo nhu cầu |
| Thiết bị quét/camera | Trả mã vạch sản phẩm để nhân viên xác nhận thao tác kho |

## 4. Mô hình dữ liệu

### Nhóm tài khoản

- `NguoiDung`: tên đăng nhập, email, mật khẩu đã băm, họ tên, số điện thoại, vai trò và trạng thái hoạt động.
- `DiaChiGiaoHang`: nhiều địa chỉ thuộc một người dùng.

### Nhóm danh mục và sản phẩm

- `DanhMuc`, `ThuongHieu` (xóa mềm, slug duy nhất).
- `SanPham`: mã sản phẩm, barcode duy nhất có điều kiện, giá, giá khuyến mãi, tồn tối thiểu, thông tin mỹ phẩm và trạng thái.
- `HinhAnhSanPham`: nhiều ảnh cho một sản phẩm.
- `LoaiDa`, `CongDung` và các bảng nối `SanPhamLoaiDa`, `SanPhamCongDung`: quan hệ nhiều-nhiều.

### Nhóm bán hàng

- `GioHang` - `ChiTietGioHang`: một giỏ cho một người dùng; một sản phẩm chỉ có một dòng trong giỏ.
- `SanPhamYeuThich`: duy nhất theo cặp người dùng - sản phẩm.
- `MaGiamGia` - `LichSuSuDungMaGiamGia`: kiểm soát thời hạn, giá trị tối thiểu, số lượt và lịch sử theo đơn.
- `DonHang` - `ChiTietDonHang`: lưu snapshot tên sản phẩm, đơn giá và số lượng tại thời điểm mua.
- `ThanhToan`: lưu nhiều lần thử thanh toán; mã giao dịch PayOS phải duy nhất khi có.
- `DanhGia`: liên kết với chi tiết đơn để bảo đảm chỉ người đã mua mới đánh giá một lần.

### Nhóm kho

- `NhaCungCap`, `Kho`, `LoSanPham` (số lô, ngày sản xuất, hạn dùng).
- `TonKho`: duy nhất theo kho - lô, là số dư hiện tại.
- `PhieuNhap` - `ChiTietPhieuNhap`, `PhieuXuat` - `ChiTietPhieuXuat`, `PhieuKiemKe` - `ChiTietKiemKe`.
- `LichSuTonKho`: sổ cái bất biến cho mọi tăng/giảm/điều chỉnh, tham chiếu chứng từ và người thực hiện.

### Nhóm AI, nội dung và vận hành

- `CuocTroChuyen` - `TinNhan` lưu phiên chatbot và tin nhắn.
- `KetQuaDuBaoTonKho` lưu lần chạy, khoảng dự báo, nhu cầu dự báo, số lượng đề xuất và cảnh báo.
- `Banner`, `BaiViet`, `NhatKyHoatDong` phục vụ nội dung và audit log.

### Quy tắc quan hệ quan trọng

- Không cascade delete từ sản phẩm/người dùng đến đơn hàng, thanh toán, chứng từ kho hoặc lịch sử kho.
- Danh mục, thương hiệu, sản phẩm ưu tiên `DaXoa`/`DangHoatDong` thay vì xóa vật lý.
- Đơn hàng có chi tiết độc lập về giá và tên để lịch sử không thay đổi khi sản phẩm bị sửa.
- Một sản phẩm có nhiều lô; khi xuất phải chọn lô theo FEFO (hạn dùng gần nhất còn đủ điều kiện).

## 5. Luồng nghiệp vụ cốt lõi

### Đặt hàng và thanh toán

1. Customer xác nhận giỏ hàng, địa chỉ và mã giảm giá.
2. Service kiểm tra lại giá, hiệu lực mã và tồn khả dụng trong transaction.
3. Tạo đơn `ChoXacNhan`; COD tạo thanh toán chờ thu, PayOS tạo bản ghi `ChoThanhToan` và payment link.
4. Webhook PayOS xác minh chữ ký, đảm bảo idempotency theo mã giao dịch rồi mới cập nhật thanh toán/đơn hàng.
5. Staff xác nhận, chuẩn bị, quét xuất kho và chuyển trạng thái theo đúng thứ tự.

### Nhập kho

1. Staff tạo phiếu nháp, quét barcode và chọn/tạo lô sản phẩm.
2. Khi xác nhận: tăng `TonKho`, ghi `LichSuTonKho`, hoàn tất phiếu trong cùng transaction.
3. Không cho sửa số lượng trực tiếp sau xác nhận; dùng phiếu điều chỉnh/kiểm kê.

### Xuất kho

1. Staff chọn đơn đã hợp lệ, quét barcode và kiểm tra đúng sản phẩm/số lượng.
2. Service phân bổ số lượng theo FEFO giữa các lô chưa hết hạn.
3. Khóa dòng tồn phù hợp trong transaction, không cho số lượng âm; giảm tồn, ghi lịch sử và hoàn tất phiếu.
4. Nếu không đủ tồn khả dụng, toàn bộ thao tác thất bại và không ghi nhận một phần.

### Kiểm kê

1. Ghi nhận tồn thực tế theo từng lô.
2. Xác nhận kiểm kê tạo chênh lệch tăng/giảm, cập nhật `TonKho` và ghi lịch sử điều chỉnh có mã chứng từ.

## 6. Kiến trúc ba chức năng AI

### AI Search

AI chỉ biến câu tiếng Việt thành DTO có schema: danh mục, thương hiệu, loại da, công dụng, thành phần, giá tối thiểu/tối đa và từ khóa. Server xác thực DTO rồi dùng EF Core truy vấn sản phẩm thật. Nếu AI lỗi, hệ thống tìm bằng từ khóa thông thường.

### Chatbot tư vấn

Server truy vấn danh sách sản phẩm phù hợp trước, sau đó mới đưa dữ liệu đã chọn và hướng dẫn an toàn cho AI tạo câu trả lời. Câu trả lời không được khẳng định dữ liệu không có trong DB, không chẩn đoán bệnh, và mỗi đề xuất phải mang liên kết xem sản phẩm.

### Dự báo tồn kho

Đầu vào là lịch sử bán, nhập, xuất và tồn theo ngày. Bản đầu dùng moving average có ghi rõ dữ liệu mẫu/độ tin cậy; có thể thay bằng ML.NET khi đã đủ dữ liệu. Công thức đề xuất nhập: `max(0, nhu cầu dự báo + tồn an toàn - tồn hiện tại)`.

## 7. Tích hợp và triển khai

- PayOS nằm sau `IPaymentGateway`; webhook là nguồn xác nhận thanh toán, có kiểm chữ ký và chống nhận trùng.
- Barcode dùng API JavaScript/camera ở client hoặc scanner như bàn phím; backend luôn tra barcode từ DB và yêu cầu người dùng xác nhận.
- Azure: App Service chạy ứng dụng, Azure SQL Database chứa dữ liệu, HTTPS bắt buộc; secrets ở App Settings hoặc Key Vault.
- Logging cấu trúc không ghi mật khẩu, connection string, API key hoặc webhook signature.

## 8. Lộ trình thực hiện

1. Hoàn tất nền .NET 8, SQL Server, xác thực cookie tự xây, phân quyền, tài khoản quản trị, layout và xử lý lỗi.
2. Danh mục, thương hiệu, sản phẩm, ảnh, loại da và công dụng.
3. Catalog công khai: danh sách, chi tiết, tìm/lọc/sắp xếp/phân trang.
4. Giỏ hàng, yêu thích và mã giảm giá.
5. Checkout, đơn hàng, COD và PayOS.
6. Quản trị/nhân viên xử lý đơn.
7. Kho, lô, tồn và nhà cung cấp.
8. Nhập kho + barcode; xuất kho + barcode; kiểm kê và lịch sử tồn.
9. AI Search, chatbot, dự báo tồn.
10. Dashboard, bảo mật, kiểm thử, Azure và chuẩn bị báo cáo/bảo vệ.

## 9. Tiêu chí hoàn thành mỗi giai đoạn

- Build không lỗi; migration và dữ liệu mẫu chạy được.
- Các endpoint có kiểm tra đầu vào, phân quyền server-side và thông báo lỗi phù hợp.
- Có kiểm thử cho luồng chính và các tình huống lỗi.
- Liệt kê rõ tệp tạo/sửa, chức năng hoàn thành, cách chạy và cách kiểm tra trước khi sang giai đoạn sau.
