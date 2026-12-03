-- BỔ SUNG THUỘC TÍNH CHO 12 SẢN PHẨM ĐÃ NHẬP BẰNG import-comem-rua-mat.sql
-- Nguồn: các trang chi tiết Cỏ Mềm bên dưới, tra cứu 08/11/2026.
-- Nội dung diễn giải ngắn; danh sách thành phần nổi bật KHÔNG thay thế nhãn INCI.
-- Chạy TOÀN BỘ file. Không sửa giá, ảnh, tồn kho, mã vạch hay cờ kinh doanh.
-- Thay mô tả/cách dùng của đúng 12 sản phẩm; chỉ bổ sung liên kết, không xóa liên kết cũ.
-- Mô tả ngắn chứa dữ liệu tư vấn vì TuVanDaService hiện truyền trường này cho AI.
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @DuLieu TABLE (
    Ma nvarchar(50) PRIMARY KEY,
    Slug nvarchar(300) NOT NULL,
    DungTich nvarchar(100) NOT NULL,
    DonVi nvarchar(50) NOT NULL,
    XuatXu nvarchar(150) NULL,
    MoTaNgan nvarchar(500) NOT NULL,
    ThanhPhan nvarchar(max) NOT NULL,
    HuongDan nvarchar(max) NOT NULL,
    ChiTiet nvarchar(max) NOT NULL,
    Nguon nvarchar(500) NOT NULL
);

INSERT INTO @DuLieu VALUES
(N'CM-RM-001', N'co-mem-sua-rua-mat-cho-da-dau-mun', N'150 ml', N'Chai', N'Việt Nam',
 N'Bọt rửa mặt cho da thường, da dầu mụn và da nhạy cảm theo hãng. Làm sạch, giữ ẩm; hỗ trợ giảm mụn. Nổi bật: rau má, Niacinamide, Panthenol, Succinic acid; có tinh dầu tràm trà và nghệ. Không phải thuốc trị mụn; kiểm tra thành phần nếu có tiền sử dị ứng.',
 N'Thành phần chính hãng liệt kê: nước, Disodium Cocoyl Glutamate, Glycerin, Betaine, Panthenol, chiết xuất rau má, Nelumbo Nucifera Flower Extract, Niacinamide, tinh dầu tràm trà, tinh dầu nghệ, Succinic acid.',
 N'Làm ướt mặt; lấy 2–4 lần nhấn bọt, xoa nhẹ mặt/cổ khoảng một phút rồi rửa kỹ. Hãng hướng dẫn dùng hai lần/ngày.',
 N'Dạng bọt; hạn dùng 24 tháng. Bảo quản khô mát. Đối chiếu nhãn trên chai khi mua vì công thức có thể thay đổi.',
 N'https://comem.vn/sp/sua-rua-mat-cho-da-dau-mun'),
(N'CM-RM-002', N'co-mem-sua-rua-mat-cho-moi-loai-da', N'150 ml', N'Chai', N'Việt Nam',
 N'Bọt rửa mặt pH 5,5 cho mọi loại da, gồm da nhạy cảm theo hãng. Làm sạch và duy trì độ ẩm. Nổi bật: Hyaluronic acid, Panthenol, tơ tằm, Betaine; có tinh dầu oải hương và chanh. Không suy ra phù hợp với mọi người có dị ứng tinh dầu.',
 N'Thành phần chính: nước, Disodium Cocoyl Glutamate, Sorbitol, Glycerin, Sodium Cocoamphoacetate, Coco Glucoside, Betaine, Panthenol, Hyaluronic acid, Hydrolyzed Silk, tinh dầu oải hương, tinh dầu chanh, Citric acid.',
 N'Làm ướt mặt, lấy 2–4 lần nhấn bọt; massage nhẹ mặt/cổ khoảng một phút rồi rửa lại. Cất nơi thoáng mát, tránh nắng.',
 N'Kết cấu bọt mềm. Hạn dùng 24 tháng, sau mở nắp 12 tháng. Thông tin phù hợp loại da là công bố của hãng, không phải bảo đảm không kích ứng.',
 N'https://comem.vn/sp/sua-rua-mat-cho-moi-loai-da'),
(N'CM-RM-003', N'co-mem-sua-rua-mat-huong-tram-tra', N'150 ml', N'Chai', N'Việt Nam',
 N'Bọt rửa mặt hương tràm trà, dòng dành cho nam. Làm sạch, duy trì độ ẩm; hỗ trợ giảm mụn và làm sáng. Nổi bật: Niacinamide, Panthenol, tinh dầu tràm trà. Trang hãng chưa chỉ rõ loại da; AI cần hỏi tình trạng da và tiền sử dị ứng trước khi gợi ý.',
 N'Thành phần chính: nước, Disodium Cocoyl Glutamate, Sorbitol, Glycerin, Sodium Cocoamphoacetate, Decyl Glucoside, Betaine, Panthenol, Niacinamide, tinh dầu tràm trà, o-Cymen-5-ol.',
 N'Làm ướt mặt, lấy 2–4 lần nhấn; massage bọt trên mặt/cổ khoảng một phút, sau đó rửa kỹ. Giữ chai nơi khô mát.',
 N'Chai vòi nhấn. Hạn dùng 24 tháng, sau mở nắp 12 tháng. Không tự gán da dầu hoặc da nhạy cảm chỉ vì có tràm trà.',
 N'https://comem.vn/sp/sua-rua-mat-tao-bot-tra-tram'),
(N'CM-RM-004', N'co-mem-sua-rua-mat-cho-da-lao-hoa', N'150 ml', N'Chai', N'Việt Nam',
 N'Bọt rửa mặt Sâm 1700 hướng đến da có dấu hiệu lão hóa. Làm sạch, giữ ẩm và làm dịu; pH 5,5. Nổi bật: sâm Lai Châu, Panthenol, Hyaluronic acid. Không phải sản phẩm điều trị nếp nhăn; hãng chưa phân loại cụ thể theo da dầu/khô/nhạy cảm.',
 N'Thành phần chính: nước, Disodium Cocoyl Glutamate, Sodium Cocoamphoacetate, Coco Glucoside, Decyl Glucoside, chiết xuất sâm Lai Châu, Sorbitol, Glycerin, Betaine, Panthenol, Hyaluronic acid.',
 N'Sau tẩy trang, làm ướt mặt; lấy 2–4 lần nhấn bọt, xoa nhẹ khoảng một phút rồi rửa sạch. Hãng hướng dẫn hai lần/ngày; dưỡng ẩm sau rửa.',
 N'Chai tạo bọt. Hạn dùng 24 tháng, sau mở nắp 12 tháng. Lão hóa là mối quan tâm của da, không đồng nghĩa da khô.',
 N'https://comem.vn/sp/sua-rua-mat-cho-da-lao-hoa'),
(N'CM-RM-005', N'co-mem-tay-te-bao-chet-sang-da-cho-da-sam-nam', N'120 g', N'Tuýp', N'Việt Nam',
 N'Tẩy tế bào chết Sơ-ri cho mọi loại da, gồm da nhạy cảm theo hãng; hướng đến da xỉn màu. Nổi bật: dẫn xuất Vitamin C, sơ-ri, Panthenol, cellulose và mật ong lên men. Có hạt scrub và PHA; không dùng như sữa rửa mặt hằng ngày, không phải thuốc trị nám.',
 N'Thành phần nổi bật: Disodium Cocoyl Glutamate, Panthenol, 3-O-Ethyl Ascorbic Acid, chiết xuất sơ-ri, Cellulose, Microcrystalline Cellulose, mật ong lên men chứa Gluconolactone và Lactobionic acid. Đây là danh sách chọn lọc, chưa phải INCI đầy đủ.',
 N'Hãng hướng dẫn 2–3 lần/tuần: làm ẩm mặt, lấy lượng nhỏ, xoa nhẹ; tránh mắt/môi, rửa sạch và dưỡng ẩm. Điều chỉnh theo khả năng dung nạp.',
 N'Tẩy tế bào chết kết hợp hạt và PHA. Hạn dùng 24 tháng, mở nắp 12 tháng. Không khẳng định chữa nám hoặc an toàn tuyệt đối cho da nhạy cảm.',
 N'https://comem.vn/sp/tay-te-bao-chet-sang-da-cho-da-sam-nam'),
(N'CM-RM-006', N'co-mem-sua-rua-mat-tao-bot-so-ri-vitamin-c', N'150 ml', N'Chai', N'Việt Nam',
 N'Bọt rửa mặt Sơ-ri Vitamin C, pH 5,5; hãng công bố phù hợp mọi loại da, gồm da nhạy cảm. Làm sạch, duy trì độ ẩm, hỗ trợ sáng da. Nổi bật: sơ-ri, 3-O-Ethyl Ascorbic Acid, Niacinamide và Panthenol. Không thay sản phẩm điều trị tăng sắc tố.',
 N'Thành phần chính: chiết xuất sơ-ri, Water, Butylene glycol, Sorbitol, Glycerin, 3-O-Ethyl Ascorbic Acid, Niacinamide, Betaine, Panthenol, Disodium Cocoyl Glutamate, Citric acid. Danh sách tóm tắt từ hãng, không phải toàn bộ INCI.',
 N'Làm ướt mặt; lấy 2–4 lần nhấn bọt, xoa nhẹ mặt/cổ rồi rửa kỹ bằng nước.',
 N'Dung dịch trong đến vàng nhạt. Hạn dùng 24 tháng, mở nắp 12 tháng. Công dụng dưỡng sáng được hãng mô tả, không bảo đảm xóa thâm nám.',
 N'https://comem.vn/sp/sua-rua-mat-tao-bot-so-ri-vitamin-c'),
(N'CM-RM-007', N'co-mem-dau-rua-mat-3s', N'50 ml', N'Chai', N'Việt Nam',
 N'Dầu rửa mặt 3S cho da thường và da khô theo hãng. Dùng ở bước đầu làm sạch hai bước để hòa tan lớp trang điểm và dầu thừa. Có dầu thầu dầu, oliu, bơ, hạt nho và tinh dầu cam/chanh. Cần nhũ hóa rồi rửa lại; chưa có công bố phù hợp da nhạy cảm.',
 N'Thành phần chính: dầu thầu dầu, dầu oliu, dầu quả bơ, dầu hạt nho, Polysorbate 80, Polysorbate 20, tinh dầu cam ngọt, tinh dầu chanh sần.',
 N'Massage dầu để hòa tan lớp trang điểm; thêm nước bằng tay ướt và xoa cho dầu chuyển trắng sữa, lau sạch bằng bông. Rửa tiếp bằng sản phẩm rửa mặt. Tránh nuốt.',
 N'Dạng dầu; hạn dùng 18 tháng, mở nắp 6 tháng. Tránh nắng/nhiệt. Không đồng nhất dầu rửa mặt với bọt rửa mặt một bước.',
 N'https://comem.vn/sp/dau-rua-mat-3s'),
(N'CM-RM-008', N'co-mem-bot-rua-mat-taptap', N'50 g', N'Chai', N'Việt Nam',
 N'Bột thảo mộc rửa mặt Taptap; làm sạch và tẩy tế bào chết nhẹ, hỗ trợ giảm mụn cám/đầu đen theo hãng. Có đậu xanh, đậu đỏ, yến mạch, cám gạo, trà xanh, bạch chỉ. Chưa có phân loại da rõ cho toàn công thức; hỏi dị ứng/nguy cơ kích ứng trước khi gợi ý.',
 N'Thành phần chính: bột đậu xanh, bột đậu đỏ, bột yến mạch, bột cám gạo, bột trà xanh, bột rễ bạch chỉ.',
 N'Làm ướt mặt; trộn ít bột với vài giọt nước thành hỗn hợp sệt, xoa nhẹ rồi rửa sạch. Đậy kín; không để nước lọt vào chai.',
 N'Chai thủy tinh chứa bột. Hạn dùng 12 tháng, mở nắp 2 tháng. Lợi ích của yến mạch không chứng minh toàn công thức phù hợp mọi da nhạy cảm.',
 N'https://comem.vn/sp/bot-rua-mat-taptap'),
(N'CM-RM-009', N'co-mem-xa-bong-huong-gac-nghe', N'90 g', N'Bánh', NULL,
 N'Xà bông Gấc Nghệ cho da khô, thường, hỗn hợp và nhạy cảm theo hãng. Dùng rửa mặt/tắm/rửa tay, làm sạch và giữ cảm giác mềm da. Có dầu dừa, oliu, cám gạo, dầu gấc và tinh dầu nghệ. Không suy ra chữa sẹo hoặc bảo đảm không kích ứng.',
 N'Thành phần nổi bật: dầu dừa, dầu oliu, dầu cám gạo, dầu gấc, tinh dầu nghệ. Chưa có INCI đầy đủ theo từng lô.',
 N'Làm ướt mặt; tạo bọt từ bánh bằng tay rồi massage bọt trên da, rửa kỹ. Khi tắm có thể dùng túi tạo bọt và tráng sạch.',
 N'Bánh cứng, kèm túi lưới; hạn dùng 24 tháng. Trang chi tiết chưa xác nhận riêng xuất xứ và thời gian dùng sau mở. Có tinh dầu, cần xét tiền sử dị ứng.',
 N'https://comem.vn/sp/xa-bong-huong-gac-nghe'),
(N'CM-RM-010', N'co-mem-xa-bong-thien-nhien-tram-tra', N'90 g', N'Bánh', NULL,
 N'Xà bông Tràm Trà cho da dầu, da hỗn hợp và da nhạy cảm thiên dầu theo hãng. Làm sạch, hỗ trợ giảm mụn; có dầu dừa, oliu, cám gạo, thầu dầu, mù u và tinh dầu tràm trà. Không mở rộng công bố thành phù hợp mọi da nhạy cảm; không phải thuốc trị mụn.',
 N'Thành phần nổi bật: dầu oliu, dầu cám gạo, dầu thầu dầu, dầu dừa, tinh dầu tràm trà, dầu mù u. Chưa có INCI đầy đủ theo từng lô.',
 N'Làm ướt mặt, dùng tay tạo bọt từ bánh; xoa bọt nhẹ trên mặt rồi rửa kỹ. Có thể dùng tắm/rửa tay và tráng sạch.',
 N'Bánh cứng, kèm túi lưới; hạn dùng 24 tháng. Xuất xứ riêng và thời gian dùng sau mở chưa được trang chi tiết xác nhận. Công bố da nhạy cảm giới hạn ở thiên dầu.',
 N'https://comem.vn/sp/banh-xa-bong-rua-mat-tram-tra'),
(N'CM-RM-011', N'co-mem-tay-da-chet-cho-moi-loai-da', N'120 g', N'Tuýp', NULL,
 N'Tẩy tế bào chết cho mọi loại da theo hãng, pH 5–5,5. Có silica/cellulose, Bromelain, Pentavitin, Panthenol, tơ tằm và dầu mù u; công thức có Fragrance. Làm sạch tế bào chết và giữ ẩm. Tránh vùng da tổn thương, điều chỉnh tần suất; không thay sữa rửa mặt hằng ngày.',
 N'Thành phần nổi bật: Glycerin, Panthenol, Hydrolyzed Silk, Saccharide Isomerate, Allantoin, Bromelain, dầu mù u, bơ hạt mỡ, dầu cám gạo, Cellulose, Hydrated Silica, bột trà xanh, Kaolin, Tocopherol, Phenoxyethanol, Fragrance. Danh sách chọn lọc, không phải INCI đầy đủ.',
 N'Làm ướt mặt, lấy lượng vừa đủ và xoa nhẹ; tránh chà mạnh, rửa sạch. Không dùng trên vết thương/da đang tổn thương; không tẩy quá mức.',
 N'Tẩy tế bào chết bằng hạt kết hợp enzyme. Hạn dùng 24 tháng, mở nắp 12 tháng. Hãng chưa nêu tần suất cố định; AI không tự gán dùng mỗi ngày. Xuất xứ riêng chưa xác nhận.',
 N'https://comem.vn/sp/tay-da-chet-cho-moi-loai-da'),
(N'CM-RM-012', N'co-mem-xa-bong-thien-nhien-tra-xanh', N'90 g', N'Bánh', NULL,
 N'Xà bông thiên nhiên biến thể Trà xanh, dùng rửa mặt/tắm/rửa tay. Có bột trà xanh và tinh dầu bạc hà; nền dầu thực vật. Hãng chưa chỉ rõ loại da cho biến thể này. Không tự gán phù hợp da nhạy cảm hoặc sao chép thành phần của hương khác.',
 N'Nền chung hãng nêu: dầu dừa, oliu, cọ, cám gạo, thầu dầu và nước. Riêng Trà xanh: bột trà xanh, tinh dầu bạc hà. Trang chung nhiều hương chưa cung cấp INCI riêng đầy đủ cho biến thể này.',
 N'Làm ướt mặt, tạo bọt từ bánh bằng tay rồi xoa bọt nhẹ và rửa sạch. Khi tắm có thể dùng túi lưới tạo bọt rồi tráng sạch.',
 N'Bánh cứng, kèm túi tạo bọt; hạn dùng 24 tháng. Chỉ nhập biến thể Trà xanh. Xuất xứ riêng và hạn sau mở chưa xác nhận. Không gán khả năng trị bệnh từ công dụng nguyên liệu.',
 N'https://comem.vn/sp/xa-bong-thien-nhien?option=Tr%C3%A0+xanh');

DECLARE @Da TABLE (Ma nvarchar(50), Ten nvarchar(100), PRIMARY KEY (Ma, Ten));
INSERT INTO @Da VALUES
(N'CM-RM-001',N'Da thường'),(N'CM-RM-001',N'Da dầu'),(N'CM-RM-001',N'Da nhạy cảm'),
(N'CM-RM-002',N'Da thường'),(N'CM-RM-002',N'Da dầu'),(N'CM-RM-002',N'Da khô'),(N'CM-RM-002',N'Da hỗn hợp'),(N'CM-RM-002',N'Da nhạy cảm'),
(N'CM-RM-004',N'Da lão hóa'),
(N'CM-RM-005',N'Da thường'),(N'CM-RM-005',N'Da dầu'),(N'CM-RM-005',N'Da khô'),(N'CM-RM-005',N'Da hỗn hợp'),(N'CM-RM-005',N'Da nhạy cảm'),
(N'CM-RM-006',N'Da thường'),(N'CM-RM-006',N'Da dầu'),(N'CM-RM-006',N'Da khô'),(N'CM-RM-006',N'Da hỗn hợp'),(N'CM-RM-006',N'Da nhạy cảm'),
(N'CM-RM-007',N'Da thường'),(N'CM-RM-007',N'Da khô'),
(N'CM-RM-009',N'Da thường'),(N'CM-RM-009',N'Da khô'),(N'CM-RM-009',N'Da hỗn hợp'),(N'CM-RM-009',N'Da nhạy cảm'),
(N'CM-RM-010',N'Da dầu'),(N'CM-RM-010',N'Da hỗn hợp'),(N'CM-RM-010',N'Da nhạy cảm thiên dầu'),
(N'CM-RM-011',N'Da thường'),(N'CM-RM-011',N'Da dầu'),(N'CM-RM-011',N'Da khô'),(N'CM-RM-011',N'Da hỗn hợp'),(N'CM-RM-011',N'Da nhạy cảm');
-- 003, 008, 012 không có công bố đủ rõ cho toàn công thức: không tự gán loại da.

DECLARE @CongDung TABLE (Ma nvarchar(50), Ten nvarchar(100), PRIMARY KEY (Ma, Ten));
INSERT INTO @CongDung VALUES
(N'CM-RM-001',N'Làm sạch da'),(N'CM-RM-001',N'Dưỡng ẩm'),(N'CM-RM-001',N'Hỗ trợ giảm mụn'),
(N'CM-RM-002',N'Làm sạch da'),(N'CM-RM-002',N'Dưỡng ẩm'),
(N'CM-RM-003',N'Làm sạch da'),(N'CM-RM-003',N'Dưỡng ẩm'),(N'CM-RM-003',N'Hỗ trợ giảm mụn'),(N'CM-RM-003',N'Hỗ trợ sáng da'),
(N'CM-RM-004',N'Làm sạch da'),(N'CM-RM-004',N'Dưỡng ẩm'),(N'CM-RM-004',N'Làm dịu da'),
(N'CM-RM-005',N'Tẩy tế bào chết'),(N'CM-RM-005',N'Hỗ trợ sáng da'),(N'CM-RM-005',N'Dưỡng ẩm'),
(N'CM-RM-006',N'Làm sạch da'),(N'CM-RM-006',N'Dưỡng ẩm'),(N'CM-RM-006',N'Hỗ trợ sáng da'),
(N'CM-RM-007',N'Làm sạch da'),(N'CM-RM-007',N'Tẩy trang'),
(N'CM-RM-008',N'Làm sạch da'),(N'CM-RM-008',N'Tẩy tế bào chết'),(N'CM-RM-008',N'Hỗ trợ giảm mụn'),
(N'CM-RM-009',N'Làm sạch da'),
(N'CM-RM-010',N'Làm sạch da'),(N'CM-RM-010',N'Hỗ trợ giảm mụn'),
(N'CM-RM-011',N'Tẩy tế bào chết'),(N'CM-RM-011',N'Dưỡng ẩm'),
(N'CM-RM-012',N'Làm sạch da');

DECLARE @ThanhPhan TABLE (Ma nvarchar(50), Ten nvarchar(100), PRIMARY KEY (Ma, Ten));
INSERT INTO @ThanhPhan VALUES
(N'CM-RM-001',N'Niacinamide'),(N'CM-RM-001',N'Panthenol'),(N'CM-RM-001',N'Rau má'),(N'CM-RM-001',N'Succinic acid'),(N'CM-RM-001',N'Tinh dầu tràm trà'),(N'CM-RM-001',N'Tinh dầu nghệ'),
(N'CM-RM-002',N'Panthenol'),(N'CM-RM-002',N'Axit hyaluronic'),(N'CM-RM-002',N'Tơ tằm thủy phân'),(N'CM-RM-002',N'Betaine'),(N'CM-RM-002',N'Tinh dầu oải hương'),(N'CM-RM-002',N'Tinh dầu chanh'),
(N'CM-RM-003',N'Niacinamide'),(N'CM-RM-003',N'Panthenol'),(N'CM-RM-003',N'Tinh dầu tràm trà'),
(N'CM-RM-004',N'Sâm Lai Châu'),(N'CM-RM-004',N'Panthenol'),(N'CM-RM-004',N'Axit hyaluronic'),
(N'CM-RM-005',N'Chiết xuất sơ-ri'),(N'CM-RM-005',N'3-O-Ethyl Ascorbic Acid'),(N'CM-RM-005',N'Panthenol'),(N'CM-RM-005',N'Cellulose'),(N'CM-RM-005',N'Mật ong lên men'),(N'CM-RM-005',N'Gluconolactone'),(N'CM-RM-005',N'Lactobionic acid'),
(N'CM-RM-006',N'Chiết xuất sơ-ri'),(N'CM-RM-006',N'3-O-Ethyl Ascorbic Acid'),(N'CM-RM-006',N'Niacinamide'),(N'CM-RM-006',N'Panthenol'),
(N'CM-RM-007',N'Dầu thầu dầu'),(N'CM-RM-007',N'Dầu oliu'),(N'CM-RM-007',N'Dầu quả bơ'),(N'CM-RM-007',N'Dầu hạt nho'),(N'CM-RM-007',N'Tinh dầu cam ngọt'),(N'CM-RM-007',N'Tinh dầu chanh'),
(N'CM-RM-008',N'Bột đậu xanh'),(N'CM-RM-008',N'Bột đậu đỏ'),(N'CM-RM-008',N'Bột yến mạch'),(N'CM-RM-008',N'Bột cám gạo'),(N'CM-RM-008',N'Bột trà xanh'),(N'CM-RM-008',N'Bạch chỉ'),
(N'CM-RM-009',N'Dầu dừa'),(N'CM-RM-009',N'Dầu oliu'),(N'CM-RM-009',N'Dầu cám gạo'),(N'CM-RM-009',N'Dầu gấc'),(N'CM-RM-009',N'Tinh dầu nghệ'),
(N'CM-RM-010',N'Dầu dừa'),(N'CM-RM-010',N'Dầu oliu'),(N'CM-RM-010',N'Dầu cám gạo'),(N'CM-RM-010',N'Dầu thầu dầu'),(N'CM-RM-010',N'Dầu mù u'),(N'CM-RM-010',N'Tinh dầu tràm trà'),
(N'CM-RM-011',N'Panthenol'),(N'CM-RM-011',N'Pentavitin'),(N'CM-RM-011',N'Bromelain'),(N'CM-RM-011',N'Tơ tằm thủy phân'),(N'CM-RM-011',N'Dầu mù u'),(N'CM-RM-011',N'Cellulose'),(N'CM-RM-011',N'Silica'),(N'CM-RM-011',N'Hương liệu'),
(N'CM-RM-012',N'Bột trà xanh'),(N'CM-RM-012',N'Tinh dầu bạc hà'),(N'CM-RM-012',N'Dầu dừa'),(N'CM-RM-012',N'Dầu oliu'),(N'CM-RM-012',N'Dầu cọ'),(N'CM-RM-012',N'Dầu cám gạo'),(N'CM-RM-012',N'Dầu thầu dầu');

DECLARE @Dich TABLE (Ma nvarchar(50) PRIMARY KEY, Id int NOT NULL UNIQUE);
BEGIN TRY
    BEGIN TRANSACTION;
    -- Khóa khi đọc để tránh nhập trùng nếu vô tình chạy đồng thời hai tab.
    INSERT INTO @Dich (Ma, Id)
    SELECT n.Ma, p.Id
    FROM @DuLieu n
    JOIN dbo.SanPhams p WITH (UPDLOCK, HOLDLOCK)
      ON p.MaSanPham = n.Ma AND p.DuongDan = n.Slug
    JOIN dbo.ThuongHieus t ON t.Id = p.ThuongHieuId
    WHERE (t.DuongDan = N'co-mem' OR t.TenThuongHieu = N'Cỏ Mềm')
      AND p.DaXoa = 0;

    IF (SELECT COUNT(*) FROM @Dich) <> 12
    BEGIN
        SELECT n.Ma AS SanPhamChuaKhop, n.Slug
        FROM @DuLieu n WHERE NOT EXISTS (SELECT 1 FROM @Dich d WHERE d.Ma = n.Ma);
        THROW 50003, N'Chưa khớp đủ 12 sản phẩm. Chạy file import trước, hoặc kiểm tra mã/slug/thương hiệu. Chưa lưu thay đổi.', 1;
    END;

    UPDATE p SET
        p.MoTaNgan = n.MoTaNgan,
        p.ThanhPhan = n.ThanhPhan,
        p.HuongDanSuDung = n.HuongDan,
        p.DungTich = n.DungTich,
        p.DonVi = n.DonVi,
        p.XuatXu = COALESCE(n.XuatXu, p.XuatXu),
        p.MoTaChiTiet = n.ChiTiet + NCHAR(13) + NCHAR(10)
            + N'Nguồn công bố của hãng (tra cứu 08/11/2026): ' + n.Nguon,
        p.NgayCapNhat = SYSUTCDATETIME()
    FROM dbo.SanPhams p
    JOIN @Dich d ON d.Id = p.Id JOIN @DuLieu n ON n.Ma = d.Ma;

    INSERT INTO dbo.LoaiDas (TenLoaiDa)
    SELECT DISTINCT a.Ten FROM @Da a
    WHERE NOT EXISTS (SELECT 1 FROM dbo.LoaiDas b WITH (UPDLOCK, HOLDLOCK) WHERE b.TenLoaiDa = a.Ten);
    INSERT INTO dbo.CongDungs (TenCongDung)
    SELECT DISTINCT a.Ten FROM @CongDung a
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CongDungs b WITH (UPDLOCK, HOLDLOCK) WHERE b.TenCongDung = a.Ten);
    INSERT INTO dbo.ThanhPhans (TenThanhPhan)
    SELECT DISTINCT a.Ten FROM @ThanhPhan a
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ThanhPhans b WITH (UPDLOCK, HOLDLOCK) WHERE b.TenThanhPhan = a.Ten);

    -- Tái dùng ID có sẵn; MIN bảo vệ trường hợp từ điển cũ có tên trùng.
    INSERT INTO dbo.SanPhamLoaiDas (SanPhamId, LoaiDaId)
    SELECT d.Id, l.Id FROM @Da a JOIN @Dich d ON d.Ma = a.Ma
    JOIN (SELECT TenLoaiDa, MIN(Id) Id FROM dbo.LoaiDas GROUP BY TenLoaiDa) l ON l.TenLoaiDa = a.Ten
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SanPhamLoaiDas b WHERE b.SanPhamId = d.Id AND b.LoaiDaId = l.Id);
    INSERT INTO dbo.SanPhamCongDungs (SanPhamId, CongDungId)
    SELECT d.Id, l.Id FROM @CongDung a JOIN @Dich d ON d.Ma = a.Ma
    JOIN (SELECT TenCongDung, MIN(Id) Id FROM dbo.CongDungs GROUP BY TenCongDung) l ON l.TenCongDung = a.Ten
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SanPhamCongDungs b WHERE b.SanPhamId = d.Id AND b.CongDungId = l.Id);
    INSERT INTO dbo.SanPhamThanhPhans (SanPhamId, ThanhPhanId)
    SELECT d.Id, l.Id FROM @ThanhPhan a JOIN @Dich d ON d.Ma = a.Ma
    JOIN (SELECT TenThanhPhan, MIN(Id) Id FROM dbo.ThanhPhans GROUP BY TenThanhPhan) l ON l.TenThanhPhan = a.Ten
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SanPhamThanhPhans b WHERE b.SanPhamId = d.Id AND b.ThanhPhanId = l.Id);

    COMMIT TRANSACTION;

    -- Kiểm tra kết quả: 003, 008, 012 có thể chưa có loại da, đúng theo dữ liệu nguồn.
    SELECT p.MaSanPham, p.TenSanPham, p.DungTich, p.DonVi, p.XuatXu,
        (SELECT COUNT(*) FROM dbo.SanPhamLoaiDas a WHERE a.SanPhamId = p.Id) AS SoLoaiDa,
        (SELECT COUNT(*) FROM dbo.SanPhamCongDungs a WHERE a.SanPhamId = p.Id) AS SoCongDung,
        (SELECT COUNT(*) FROM dbo.SanPhamThanhPhans a WHERE a.SanPhamId = p.Id) AS SoThanhPhan,
        p.MoTaNgan
    FROM dbo.SanPhams p JOIN @Dich d ON d.Id = p.Id ORDER BY p.MaSanPham;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
