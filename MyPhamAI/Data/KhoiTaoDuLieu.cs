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


            var daTonTai = await context.NguoiDungs
                .AnyAsync(x =>
                    x.TenDangNhap == tenDangNhap ||
                    x.Email == email);


            if (daTonTai)
            {
                return;
            }


            var quanTriVien = new NguoiDung
            {
                TenDangNhap = tenDangNhap.Trim(),

                Email = email.Trim().ToLower(),

                HoTen = "Quản trị viên",

                VaiTro = "QuanTriVien",

                DangHoatDong = true,

                NgayTao = DateTime.UtcNow
            };


            quanTriVien.MatKhauMaHoa =
                maHoaMatKhau.HashPassword(
                    quanTriVien,
                    matKhau);


            context.NguoiDungs.Add(quanTriVien);

            await context.SaveChangesAsync();

            Console.WriteLine(
                "Đã tạo tài khoản quản trị.");
        }
    }
}