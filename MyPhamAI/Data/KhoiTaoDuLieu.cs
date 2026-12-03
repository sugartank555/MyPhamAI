using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyPhamAI.Models;

namespace MyPhamAI.Data
{
    public static class KhoiTaoDuLieu
    {
        public static async Task TaoTaiKhoanQuanTriAsync(
            IServiceProvider dichVu)
        {
            using var phamVi = dichVu.CreateScope();

            var nhaCungCapDichVu = phamVi.ServiceProvider;

            var context =
                nhaCungCapDichVu.GetRequiredService<ApplicationDbContext>();

            var maHoaMatKhau =
                nhaCungCapDichVu
                    .GetRequiredService<IPasswordHasher<NguoiDung>>();

            var cauHinh =
                nhaCungCapDichVu.GetRequiredService<IConfiguration>();


            // Tự động cập nhật Migration
            await context.Database.MigrateAsync();


            var tenDangNhap =
                cauHinh["TaiKhoanQuanTri:TenDangNhap"];

            var email =
                cauHinh["TaiKhoanQuanTri:Email"];

            var matKhau =
                cauHinh["TaiKhoanQuanTri:MatKhau"];


            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                Console.WriteLine(
                    "Chưa cấu hình tài khoản quản trị.");

                return;
            }


            tenDangNhap = tenDangNhap.Trim();
            email = email.Trim().ToLowerInvariant();

            var taiKhoanTheoTen = await context.NguoiDungs
                .SingleOrDefaultAsync(x => x.TenDangNhap == tenDangNhap);

            var taiKhoanTheoEmail = await context.NguoiDungs
                .SingleOrDefaultAsync(x => x.Email == email);

            if (taiKhoanTheoTen is not null &&
                taiKhoanTheoEmail is not null &&
                taiKhoanTheoTen.Id != taiKhoanTheoEmail.Id)
            {
                throw new InvalidOperationException(
                    "Tên đăng nhập và email quản trị đang thuộc hai tài khoản khác nhau.");
            }

            var quanTriVien = taiKhoanTheoTen ?? taiKhoanTheoEmail;

            if (quanTriVien is null)
            {
                quanTriVien = new NguoiDung
                {
                    NgayTao = DateTime.UtcNow
                };

                context.NguoiDungs.Add(quanTriVien);
            }

            quanTriVien.TenDangNhap = tenDangNhap;
            quanTriVien.Email = email;
            quanTriVien.HoTen = "Quản trị viên";
            quanTriVien.VaiTro = "QuanTriVien";
            quanTriVien.DangHoatDong = true;
            quanTriVien.NgayCapNhat = DateTime.UtcNow;


            quanTriVien.MatKhauMaHoa =
                maHoaMatKhau.HashPassword(
                    quanTriVien,
                    matKhau);


            await context.SaveChangesAsync();

            Console.WriteLine(
                "Đã đồng bộ tài khoản quản trị.");
        }
    }
}
