using Microsoft.EntityFrameworkCore;
using MyPhamAI.Models;

namespace MyPhamAI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =====================================================
        // NGƯỜI DÙNG
        // =====================================================

        public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();

        public DbSet<DiaChiGiaoHang> DiaChiGiaoHangs
            => Set<DiaChiGiaoHang>();


        // =====================================================
        // SẢN PHẨM
        // =====================================================

        public DbSet<DanhMuc> DanhMucs => Set<DanhMuc>();

        public DbSet<ThuongHieu> ThuongHieus => Set<ThuongHieu>();

        public DbSet<SanPham> SanPhams => Set<SanPham>();

        public DbSet<HinhAnhSanPham> HinhAnhSanPhams
            => Set<HinhAnhSanPham>();

        public DbSet<LoaiDa> LoaiDas => Set<LoaiDa>();

        public DbSet<CongDung> CongDungs => Set<CongDung>();

        public DbSet<ThanhPhan> ThanhPhans => Set<ThanhPhan>();

        public DbSet<SanPhamLoaiDa> SanPhamLoaiDas
            => Set<SanPhamLoaiDa>();

        public DbSet<SanPhamCongDung> SanPhamCongDungs
            => Set<SanPhamCongDung>();

        public DbSet<SanPhamThanhPhan> SanPhamThanhPhans
            => Set<SanPhamThanhPhan>();


        // =====================================================
        // GIỎ HÀNG - YÊU THÍCH
        // =====================================================

        public DbSet<GioHang> GioHangs => Set<GioHang>();

        public DbSet<ChiTietGioHang> ChiTietGioHangs
            => Set<ChiTietGioHang>();

        public DbSet<SanPhamYeuThich> SanPhamYeuThichs
            => Set<SanPhamYeuThich>();


        // =====================================================
        // ĐƠN HÀNG
        // =====================================================

        public DbSet<DonHang> DonHangs => Set<DonHang>();

        public DbSet<ChiTietDonHang> ChiTietDonHangs
            => Set<ChiTietDonHang>();

        public DbSet<ThanhToan> ThanhToans => Set<ThanhToan>();

        public DbSet<MaGiamGia> MaGiamGias => Set<MaGiamGia>();

        public DbSet<LichSuSuDungMaGiamGia> LichSuSuDungMaGiamGias
            => Set<LichSuSuDungMaGiamGia>();

        public DbSet<DanhGia> DanhGias => Set<DanhGia>();


        // =====================================================
        // KHO
        // =====================================================

        public DbSet<NhaCungCap> NhaCungCaps => Set<NhaCungCap>();

        public DbSet<Kho> Khos => Set<Kho>();

        public DbSet<LoSanPham> LoSanPhams => Set<LoSanPham>();

        public DbSet<TonKho> TonKhos => Set<TonKho>();

        public DbSet<PhieuNhap> PhieuNhaps => Set<PhieuNhap>();

        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps
            => Set<ChiTietPhieuNhap>();

        public DbSet<PhieuXuat> PhieuXuats => Set<PhieuXuat>();

        public DbSet<ChiTietPhieuXuat> ChiTietPhieuXuats
            => Set<ChiTietPhieuXuat>();

        public DbSet<LichSuTonKho> LichSuTonKhos
            => Set<LichSuTonKho>();

        public DbSet<PhieuKiemKe> PhieuKiemKes
            => Set<PhieuKiemKe>();

        public DbSet<ChiTietKiemKe> ChiTietKiemKes
            => Set<ChiTietKiemKe>();


        // =====================================================
        // TRÍ TUỆ NHÂN TẠO
        // =====================================================

        public DbSet<CuocTroChuyen> CuocTroChuyens
            => Set<CuocTroChuyen>();

        public DbSet<TinNhan> TinNhans => Set<TinNhan>();

        public DbSet<AnhTinNhan> AnhTinNhans => Set<AnhTinNhan>();

        public DbSet<KetQuaDuBaoTonKho> KetQuaDuBaoTonKhos
            => Set<KetQuaDuBaoTonKho>();


        // =====================================================
        // NỘI DUNG
        // =====================================================

        public DbSet<Banner> Banners => Set<Banner>();

        public DbSet<BaiViet> BaiViets => Set<BaiViet>();

        public DbSet<NhatKyHoatDong> NhatKyHoatDongs
            => Set<NhatKyHoatDong>();


        // =====================================================
        // CẤU HÌNH
        // =====================================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // =================================================
            // NGƯỜI DÙNG
            // =================================================

            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasIndex(x => x.TenDangNhap)
                    .IsUnique();

                entity.HasIndex(x => x.Email)
                    .IsUnique();
            });


            // =================================================
            // ĐỊA CHỈ GIAO HÀNG
            // =================================================

            modelBuilder.Entity<DiaChiGiaoHang>()
                .HasOne(x => x.NguoiDung)
                .WithMany(x => x.DiaChiGiaoHangs)
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.Cascade);


            // =================================================
            // DANH MỤC
            // =================================================

            modelBuilder.Entity<DanhMuc>()
                .HasIndex(x => x.DuongDan)
                .IsUnique();

            modelBuilder.Entity<DanhMuc>()
                .HasMany(x => x.SanPhams)
                .WithOne(x => x.DanhMuc)
                .HasForeignKey(x => x.DanhMucId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // THƯƠNG HIỆU
            // =================================================

            modelBuilder.Entity<ThuongHieu>()
                .HasIndex(x => x.DuongDan)
                .IsUnique();

            modelBuilder.Entity<ThuongHieu>()
                .HasMany(x => x.SanPhams)
                .WithOne(x => x.ThuongHieu)
                .HasForeignKey(x => x.ThuongHieuId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // SẢN PHẨM
            // =================================================

            modelBuilder.Entity<SanPham>()
                .HasIndex(x => x.MaSanPham)
                .IsUnique();

            modelBuilder.Entity<SanPham>()
                .HasIndex(x => x.DuongDan)
                .IsUnique();

            modelBuilder.Entity<SanPham>()
                .HasIndex(x => x.MaVach)
                .IsUnique()
                .HasFilter("[MaVach] IS NOT NULL");


            // =================================================
            // HÌNH ẢNH SẢN PHẨM
            // =================================================

            modelBuilder.Entity<HinhAnhSanPham>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.HinhAnhSanPhams)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Cascade);


            // =================================================
            // SẢN PHẨM - LOẠI DA
            // =================================================

            modelBuilder.Entity<SanPhamLoaiDa>()
                .HasKey(x => new
                {
                    x.SanPhamId,
                    x.LoaiDaId
                });

            modelBuilder.Entity<SanPhamLoaiDa>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.SanPhamLoaiDas)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanPhamLoaiDa>()
                .HasOne(x => x.LoaiDa)
                .WithMany(x => x.SanPhamLoaiDas)
                .HasForeignKey(x => x.LoaiDaId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // SẢN PHẨM - CÔNG DỤNG
            // =================================================

            modelBuilder.Entity<SanPhamCongDung>()
                .HasKey(x => new
                {
                    x.SanPhamId,
                    x.CongDungId
                });

            modelBuilder.Entity<SanPhamCongDung>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.SanPhamCongDungs)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanPhamCongDung>()
                .HasOne(x => x.CongDung)
                .WithMany(x => x.SanPhamCongDungs)
                .HasForeignKey(x => x.CongDungId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // SẢN PHẨM - THÀNH PHẦN
            // =================================================

            modelBuilder.Entity<ThanhPhan>()
                .HasIndex(x => x.TenThanhPhan)
                .IsUnique();

            modelBuilder.Entity<ThanhPhan>().HasData(
                new ThanhPhan { Id = 1, TenThanhPhan = "Niacinamide", MoTa = "Làm sáng và hỗ trợ hàng rào bảo vệ da." },
                new ThanhPhan { Id = 2, TenThanhPhan = "Axit hyaluronic", MoTa = "Dưỡng ẩm đa tầng và lâu dài." },
                new ThanhPhan { Id = 3, TenThanhPhan = "Ceramide", MoTa = "Bổ sung và củng cố hàng rào da." },
                new ThanhPhan { Id = 4, TenThanhPhan = "Panthenol", MoTa = "Làm dịu làn da mỏng manh, căng thẳng." });

            modelBuilder.Entity<SanPhamThanhPhan>()
                .HasKey(x => new { x.SanPhamId, x.ThanhPhanId });

            modelBuilder.Entity<SanPhamThanhPhan>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.SanPhamThanhPhans)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SanPhamThanhPhan>()
                .HasOne(x => x.ThanhPhan)
                .WithMany(x => x.SanPhamThanhPhans)
                .HasForeignKey(x => x.ThanhPhanId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // GIỎ HÀNG
            // Một người dùng có một giỏ hàng
            // =================================================

            modelBuilder.Entity<GioHang>()
                .HasIndex(x => x.NguoiDungId)
                .IsUnique();

            modelBuilder.Entity<GioHang>()
                .HasOne(x => x.NguoiDung)
                .WithOne(x => x.GioHang)
                .HasForeignKey<GioHang>(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.Cascade);


            // =================================================
            // CHI TIẾT GIỎ HÀNG
            // =================================================

            modelBuilder.Entity<ChiTietGioHang>()
                .HasIndex(x => new
                {
                    x.GioHangId,
                    x.SanPhamId
                })
                .IsUnique();

            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.GioHang)
                .WithMany(x => x.ChiTietGioHangs)
                .HasForeignKey(x => x.GioHangId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // SẢN PHẨM YÊU THÍCH
            // =================================================

            modelBuilder.Entity<SanPhamYeuThich>()
                .HasIndex(x => new
                {
                    x.NguoiDungId,
                    x.SanPhamId
                })
                .IsUnique();

            modelBuilder.Entity<SanPhamYeuThich>()
                .HasOne(x => x.NguoiDung)
                .WithMany(x => x.SanPhamYeuThichs)
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SanPhamYeuThich>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // MÃ GIẢM GIÁ
            // =================================================

            modelBuilder.Entity<MaGiamGia>()
                .HasIndex(x => x.Ma)
                .IsUnique();


            // =================================================
            // ĐƠN HÀNG
            // =================================================

            modelBuilder.Entity<DonHang>()
                .HasIndex(x => x.MaDonHang)
                .IsUnique();

            modelBuilder.Entity<DonHang>()
                .HasOne(x => x.NguoiDung)
                .WithMany(x => x.DonHangs)
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DonHang>()
                .HasOne(x => x.MaGiamGia)
                .WithMany(x => x.DonHangs)
                .HasForeignKey(x => x.MaGiamGiaId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // CHI TIẾT ĐƠN HÀNG
            // =================================================

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(x => x.DonHang)
                .WithMany(x => x.ChiTietDonHangs)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // THANH TOÁN
            // =================================================

            modelBuilder.Entity<ThanhToan>()
                .HasOne(x => x.DonHang)
                .WithMany(x => x.ThanhToans)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // LỊCH SỬ SỬ DỤNG MÃ GIẢM GIÁ
            // =================================================

            modelBuilder.Entity<LichSuSuDungMaGiamGia>()
                .HasIndex(x => x.DonHangId)
                .IsUnique();

            modelBuilder.Entity<LichSuSuDungMaGiamGia>()
                .HasOne(x => x.MaGiamGia)
                .WithMany(x => x.LichSuSuDungMaGiamGias)
                .HasForeignKey(x => x.MaGiamGiaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LichSuSuDungMaGiamGia>()
                .HasOne(x => x.NguoiDung)
                .WithMany()
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LichSuSuDungMaGiamGia>()
                .HasOne(x => x.DonHang)
                .WithOne()
                .HasForeignKey<LichSuSuDungMaGiamGia>(
                    x => x.DonHangId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // ĐÁNH GIÁ
            // Một chi tiết đơn chỉ được đánh giá một lần
            // =================================================

            modelBuilder.Entity<DanhGia>()
                .HasIndex(x => x.ChiTietDonHangId)
                .IsUnique();

            modelBuilder.Entity<DanhGia>()
                .HasOne(x => x.NguoiDung)
                .WithMany(x => x.DanhGias)
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DanhGia>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.DanhGias)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DanhGia>()
                .HasOne(x => x.ChiTietDonHang)
                .WithOne(x => x.DanhGia)
                .HasForeignKey<DanhGia>(
                    x => x.ChiTietDonHangId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // NHÀ CUNG CẤP
            // =================================================

            modelBuilder.Entity<NhaCungCap>()
                .HasIndex(x => x.MaNhaCungCap)
                .IsUnique();


            // =================================================
            // KHO
            // =================================================

            modelBuilder.Entity<Kho>()
                .HasIndex(x => x.MaKho)
                .IsUnique();


            // =================================================
            // LÔ SẢN PHẨM
            // =================================================

            modelBuilder.Entity<LoSanPham>()
                .HasIndex(x => new
                {
                    x.SanPhamId,
                    x.SoLo
                })
                .IsUnique();

            modelBuilder.Entity<LoSanPham>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.LoSanPhams)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LoSanPham>()
                .HasOne(x => x.NhaCungCap)
                .WithMany(x => x.LoSanPhams)
                .HasForeignKey(x => x.NhaCungCapId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // TỒN KHO
            // Một lô trong một kho chỉ có một dòng tồn
            // =================================================

            modelBuilder.Entity<TonKho>()
                .HasIndex(x => new
                {
                    x.KhoId,
                    x.LoSanPhamId
                })
                .IsUnique();

            modelBuilder.Entity<TonKho>()
                .HasOne(x => x.Kho)
                .WithMany(x => x.TonKhos)
                .HasForeignKey(x => x.KhoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TonKho>()
                .HasOne(x => x.LoSanPham)
                .WithMany(x => x.TonKhos)
                .HasForeignKey(x => x.LoSanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // PHIẾU NHẬP
            // =================================================

            modelBuilder.Entity<PhieuNhap>()
                .HasIndex(x => x.MaPhieuNhap)
                .IsUnique();

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(x => x.NhaCungCap)
                .WithMany(x => x.PhieuNhaps)
                .HasForeignKey(x => x.NhaCungCapId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(x => x.Kho)
                .WithMany()
                .HasForeignKey(x => x.KhoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(x => x.NhanVien)
                .WithMany()
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // CHI TIẾT PHIẾU NHẬP
            // =================================================

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.PhieuNhap)
                .WithMany(x => x.ChiTietPhieuNhaps)
                .HasForeignKey(x => x.PhieuNhapId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.LoSanPham)
                .WithMany()
                .HasForeignKey(x => x.LoSanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // PHIẾU XUẤT
            // =================================================

            modelBuilder.Entity<PhieuXuat>()
                .HasIndex(x => x.MaPhieuXuat)
                .IsUnique();

            modelBuilder.Entity<PhieuXuat>()
                .HasOne(x => x.Kho)
                .WithMany()
                .HasForeignKey(x => x.KhoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuXuat>()
                .HasOne(x => x.NhanVien)
                .WithMany()
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuXuat>()
                .HasOne(x => x.DonHang)
                .WithMany()
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // CHI TIẾT PHIẾU XUẤT
            // =================================================

            modelBuilder.Entity<ChiTietPhieuXuat>()
                .HasOne(x => x.PhieuXuat)
                .WithMany(x => x.ChiTietPhieuXuats)
                .HasForeignKey(x => x.PhieuXuatId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietPhieuXuat>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChiTietPhieuXuat>()
                .HasOne(x => x.LoSanPham)
                .WithMany()
                .HasForeignKey(x => x.LoSanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // LỊCH SỬ TỒN KHO
            // Đây là dữ liệu lịch sử nên không Cascade
            // =================================================

            modelBuilder.Entity<LichSuTonKho>()
                .HasOne(x => x.Kho)
                .WithMany()
                .HasForeignKey(x => x.KhoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LichSuTonKho>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LichSuTonKho>()
                .HasOne(x => x.LoSanPham)
                .WithMany()
                .HasForeignKey(x => x.LoSanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<LichSuTonKho>()
                .HasOne(x => x.NhanVien)
                .WithMany()
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // PHIẾU KIỂM KÊ
            // =================================================

            modelBuilder.Entity<PhieuKiemKe>()
                .HasIndex(x => x.MaPhieuKiemKe)
                .IsUnique();

            modelBuilder.Entity<PhieuKiemKe>()
                .HasOne(x => x.Kho)
                .WithMany()
                .HasForeignKey(x => x.KhoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<PhieuKiemKe>()
                .HasOne(x => x.NhanVien)
                .WithMany()
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // CHI TIẾT KIỂM KÊ
            // =================================================

            modelBuilder.Entity<ChiTietKiemKe>()
                .HasOne(x => x.PhieuKiemKe)
                .WithMany(x => x.ChiTietKiemKes)
                .HasForeignKey(x => x.PhieuKiemKeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietKiemKe>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChiTietKiemKe>()
                .HasOne(x => x.LoSanPham)
                .WithMany()
                .HasForeignKey(x => x.LoSanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // CUỘC TRÒ CHUYỆN AI
            // =================================================

            modelBuilder.Entity<CuocTroChuyen>()
                .HasOne(x => x.NguoiDung)
                .WithMany(x => x.CuocTroChuyens)
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CuocTroChuyen>()
                .HasOne(x => x.NhanVienPhuTrach)
                .WithMany(x => x.CuocTroChuyenPhuTrachs)
                .HasForeignKey(x => x.NhanVienPhuTrachId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CuocTroChuyen>()
                .HasIndex(x => new { x.Loai, x.TrangThai, x.NhanVienPhuTrachId });


            // =================================================
            // TIN NHẮN AI
            // =================================================

            modelBuilder.Entity<TinNhan>()
                .HasOne(x => x.CuocTroChuyen)
                .WithMany(x => x.TinNhans)
                .HasForeignKey(x => x.CuocTroChuyenId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TinNhan>()
                .HasOne(x => x.NguoiGui)
                .WithMany()
                .HasForeignKey(x => x.NguoiGuiId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AnhTinNhan>()
                .HasOne(x => x.TinNhan)
                .WithOne(x => x.Anh)
                .HasForeignKey<AnhTinNhan>(x => x.TinNhanId)
                .OnDelete(DeleteBehavior.Cascade);


            // =================================================
            // KẾT QUẢ DỰ BÁO TỒN KHO
            // =================================================

            modelBuilder.Entity<KetQuaDuBaoTonKho>()
                .HasOne(x => x.SanPham)
                .WithMany()
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // BÀI VIẾT
            // =================================================

            modelBuilder.Entity<BaiViet>()
                .HasIndex(x => x.DuongDan)
                .IsUnique();

            modelBuilder.Entity<BaiViet>()
                .HasOne(x => x.TacGia)
                .WithMany()
                .HasForeignKey(x => x.TacGiaId)
                .OnDelete(DeleteBehavior.NoAction);


            // =================================================
            // NHẬT KÝ HOẠT ĐỘNG
            // =================================================

            modelBuilder.Entity<NhatKyHoatDong>()
                .HasOne(x => x.NguoiDung)
                .WithMany()
                .HasForeignKey(x => x.NguoiDungId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
