-- Nguồn tên và giá: https://comem.vn/cm/rua-mat
-- Ngày lấy dữ liệu: 08/11/2026. Giá có thể thay đổi.
-- GiaBan = giá gạch ngang; GiaKhuyenMai = giá đang hiển thị ở trang danh mục.
-- Ảnh dùng URL công khai từ các trang chi tiết; chưa tải về máy chủ website.
-- Chỉ thêm mới, không sửa sản phẩm cũ; không tạo mã vạch, lô hàng hoặc tồn kho giả.
-- Chạy TOÀN BỘ file trong một lần bằng Azure SQL Query Editor.
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Nguon TABLE (
    MaSanPham nvarchar(50) PRIMARY KEY,
    TenSanPham nvarchar(255) NOT NULL,
    DuongDan nvarchar(300) NOT NULL UNIQUE,
    GiaBan decimal(18,2) NOT NULL,
    GiaKhuyenMai decimal(18,2) NOT NULL,
    Anh nvarchar(500) NOT NULL
);

INSERT INTO @Nguon VALUES
(N'CM-RM-001', N'Sữa Rửa Mặt Cho Da Dầu Mụn', N'co-mem-sua-rua-mat-cho-da-dau-mun', 180000, 130000,
 N'https://media.comem.vn/uploads/2026/08/sua-rua-mat-cho-da-dau-mun_sp2x.webp'),
(N'CM-RM-002', N'Sữa Rửa Mặt Cho Mọi Loại Da', N'co-mem-sua-rua-mat-cho-moi-loai-da', 150000, 105000,
 N'https://media.comem.vn/uploads/2026/07/sua-rua-mat-cho-moi-loai-da-new-1_sp2x.webp'),
(N'CM-RM-003', N'Sữa rửa mặt hương Tràm Trà', N'co-mem-sua-rua-mat-huong-tram-tra', 180000, 130000,
 N'https://media.comem.vn/uploads/2026/08/sua-rua-mat-h____ng-tra-tram_sp2x.webp'),
(N'CM-RM-004', N'Sữa Rửa Mặt Cho Da Lão Hóa', N'co-mem-sua-rua-mat-cho-da-lao-hoa', 252000, 220000,
 N'https://media.comem.vn/uploads/2026/10/sua-rua-mat-cho-da-lao-hoa_sp2x.webp'),
(N'CM-RM-005', N'Tẩy Tế Bào Chết Sáng Da Cho Da Sạm Nám', N'co-mem-tay-te-bao-chet-sang-da-cho-da-sam-nam', 217000, 185000,
 N'https://media.comem.vn/uploads/2026/10/tay-te-bao-chet-sang-da-cho-da-sam-nam_sp2x.webp'),
(N'CM-RM-006', N'Sữa rửa mặt Tạo bọt Sơ-ri Vitamin C', N'co-mem-sua-rua-mat-tao-bot-so-ri-vitamin-c', 212000, 180000,
 N'https://media.comem.vn/uploads/2024/09/ava_SRM_C_sp2x.webp'),
(N'CM-RM-007', N'Dầu rửa mặt 3S - Cho da sạch, sáng, se', N'co-mem-dau-rua-mat-3s', 202000, 170000,
 N'https://media.comem.vn/uploads/March2023/dau-rua-mat-3s_sp2x.webp'),
(N'CM-RM-008', N'Bột rửa mặt Taptap', N'co-mem-bot-rua-mat-taptap', 122000, 90000,
 N'https://media.comem.vn/uploads/2024/07/Frame_1034_sp2x.webp'),
(N'CM-RM-009', N'Xà Bông Hương Gấc Nghệ', N'co-mem-xa-bong-huong-gac-nghe', 162000, 130000,
 N'https://media.comem.vn/uploads/August2023/xa-bong-thien-nhien-gac-nghe-1_49_sp2x.webp'),
(N'CM-RM-010', N'Xà Bông Thiên Nhiên Tràm Trà', N'co-mem-xa-bong-thien-nhien-tram-tra', 162000, 130000,
 N'https://media.comem.vn/uploads/November2022/xa-bong-thien-nhien-tram-tra_sp2x.webp'),
(N'CM-RM-011', N'Tẩy Da Chết Cho Mọi Loại Da', N'co-mem-tay-da-chet-cho-moi-loai-da', 297000, 185000,
 N'https://media.comem.vn/uploads/2026/10/tay-da-chet-cho-moi-loai-da-km_sp2x.webp'),
(N'CM-RM-012', N'Xà bông Thiên nhiên hương thảo mộc (Tặng túi tạo bọt) - Trà xanh', N'co-mem-xa-bong-thien-nhien-tra-xanh', 162000, 130000,
 N'https://media.comem.vn/uploads/February2023/xa-bong-thien-nhien-tra-xanh_94_sp2x.webp');

DECLARE @Moi TABLE (Id int PRIMARY KEY, MaSanPham nvarchar(50));
DECLARE @DanhMucId int, @ThuongHieuId int;
DECLARE @NgayTao datetime2 = SYSUTCDATETIME();

BEGIN TRY
    BEGIN TRANSACTION;

    SELECT TOP (1) @DanhMucId = Id
    FROM dbo.DanhMucs WITH (UPDLOCK, HOLDLOCK)
    WHERE DuongDan = N'rua-mat' OR TenDanhMuc = N'Rửa mặt'
    ORDER BY DaXoa, HienThi DESC, Id;

    IF @DanhMucId IS NULL
    BEGIN
        INSERT INTO dbo.DanhMucs
            (TenDanhMuc, DuongDan, HienThi, DaXoa, NgayTao)
        VALUES (N'Rửa mặt', N'rua-mat', 1, 0, @NgayTao);
        SET @DanhMucId = CONVERT(int, SCOPE_IDENTITY());
    END;

    SELECT TOP (1) @ThuongHieuId = Id
    FROM dbo.ThuongHieus WITH (UPDLOCK, HOLDLOCK)
    WHERE DuongDan = N'co-mem' OR TenThuongHieu = N'Cỏ Mềm'
    ORDER BY DaXoa, HienThi DESC, Id;

    IF @ThuongHieuId IS NULL
    BEGIN
        INSERT INTO dbo.ThuongHieus
            (TenThuongHieu, DuongDan, HienThi, DaXoa, NgayTao)
        VALUES (N'Cỏ Mềm', N'co-mem', 1, 0, @NgayTao);
        SET @ThuongHieuId = CONVERT(int, SCOPE_IDENTITY());
    END;

    IF EXISTS (SELECT 1 FROM dbo.DanhMucs WHERE Id = @DanhMucId AND (DaXoa = 1 OR HienThi = 0))
       OR EXISTS (SELECT 1 FROM dbo.ThuongHieus WHERE Id = @ThuongHieuId AND (DaXoa = 1 OR HienThi = 0))
        THROW 50001, N'Danh mục hoặc thương hiệu đang bị ẩn/xóa. Hãy kiểm tra trước khi nhập.', 1;

    -- Dừng nếu mã/slug đã được dùng cho một sản phẩm khác.
    IF EXISTS (
        SELECT 1 FROM @Nguon n
        JOIN dbo.SanPhams p WITH (UPDLOCK, HOLDLOCK)
          ON p.MaSanPham = n.MaSanPham OR p.DuongDan = n.DuongDan
        WHERE p.TenSanPham <> n.TenSanPham OR p.ThuongHieuId <> @ThuongHieuId
    )
        THROW 50002, N'Mã hoặc đường dẫn trùng sản phẩm khác. Chưa có thay đổi nào được lưu.', 1;

    INSERT INTO dbo.SanPhams
        (MaSanPham, TenSanPham, DuongDan, DanhMucId, ThuongHieuId,
         GiaBan, GiaKhuyenMai, MucTonToiThieu, TrangThai,
         NoiBat, SanPhamMoi, DaXoa, NgayTao)
    OUTPUT inserted.Id, inserted.MaSanPham INTO @Moi (Id, MaSanPham)
    SELECT n.MaSanPham, n.TenSanPham, n.DuongDan, @DanhMucId, @ThuongHieuId,
           n.GiaBan, n.GiaKhuyenMai, 0, N'DangBan', 0, 0, 0, @NgayTao
    FROM @Nguon n
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.SanPhams p WITH (UPDLOCK, HOLDLOCK)
        WHERE p.MaSanPham = n.MaSanPham
           OR p.DuongDan = n.DuongDan
           OR (p.TenSanPham = n.TenSanPham AND p.ThuongHieuId = @ThuongHieuId)
    );

    -- Chỉ thêm ảnh cho những sản phẩm vừa tạo trong lần chạy này.
    INSERT INTO dbo.HinhAnhSanPhams (SanPhamId, DuongDan, LaAnhChinh, ThuTu)
    SELECT m.Id, n.Anh, 1, 0
    FROM @Moi m JOIN @Nguon n ON n.MaSanPham = m.MaSanPham;

    COMMIT TRANSACTION;

    SELECT (SELECT COUNT(*) FROM @Nguon) AS SoSanPhamNguon,
           (SELECT COUNT(*) FROM @Moi) AS SoSanPhamVuaThem,
           (SELECT COUNT(*) FROM @Nguon) - (SELECT COUNT(*) FROM @Moi) AS SoSanPhamDaCo;

    SELECT p.Id, p.MaSanPham, p.TenSanPham, p.GiaBan, p.GiaKhuyenMai,
           p.TrangThai, a.DuongDan AS AnhChinh
    FROM @Moi m
    JOIN dbo.SanPhams p ON p.Id = m.Id
    LEFT JOIN dbo.HinhAnhSanPhams a ON a.SanPhamId = p.Id AND a.LaAnhChinh = 1
    ORDER BY p.MaSanPham;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
