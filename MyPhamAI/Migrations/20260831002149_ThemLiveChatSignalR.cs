using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPhamAI.Migrations
{
    /// <inheritdoc />
    public partial class ThemLiveChatSignalR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NguoiGuiId",
                table: "TinNhans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Loai",
                table: "CuocTroChuyens",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "TuVanAI");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDong",
                table: "CuocTroChuyens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayNhan",
                table: "CuocTroChuyens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhanVienPhuTrachId",
                table: "CuocTroChuyens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrangThai",
                table: "CuocTroChuyens",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "KhongApDung");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhans_NguoiGuiId",
                table: "TinNhans",
                column: "NguoiGuiId");

            migrationBuilder.CreateIndex(
                name: "IX_CuocTroChuyens_Loai_TrangThai_NhanVienPhuTrachId",
                table: "CuocTroChuyens",
                columns: new[] { "Loai", "TrangThai", "NhanVienPhuTrachId" });

            migrationBuilder.CreateIndex(
                name: "IX_CuocTroChuyens_NhanVienPhuTrachId",
                table: "CuocTroChuyens",
                column: "NhanVienPhuTrachId");

            migrationBuilder.AddForeignKey(
                name: "FK_CuocTroChuyens_NguoiDungs_NhanVienPhuTrachId",
                table: "CuocTroChuyens",
                column: "NhanVienPhuTrachId",
                principalTable: "NguoiDungs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TinNhans_NguoiDungs_NguoiGuiId",
                table: "TinNhans",
                column: "NguoiGuiId",
                principalTable: "NguoiDungs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CuocTroChuyens_NguoiDungs_NhanVienPhuTrachId",
                table: "CuocTroChuyens");

            migrationBuilder.DropForeignKey(
                name: "FK_TinNhans_NguoiDungs_NguoiGuiId",
                table: "TinNhans");

            migrationBuilder.DropIndex(
                name: "IX_TinNhans_NguoiGuiId",
                table: "TinNhans");

            migrationBuilder.DropIndex(
                name: "IX_CuocTroChuyens_Loai_TrangThai_NhanVienPhuTrachId",
                table: "CuocTroChuyens");

            migrationBuilder.DropIndex(
                name: "IX_CuocTroChuyens_NhanVienPhuTrachId",
                table: "CuocTroChuyens");

            migrationBuilder.DropColumn(
                name: "NguoiGuiId",
                table: "TinNhans");

            migrationBuilder.DropColumn(
                name: "Loai",
                table: "CuocTroChuyens");

            migrationBuilder.DropColumn(
                name: "NgayDong",
                table: "CuocTroChuyens");

            migrationBuilder.DropColumn(
                name: "NgayNhan",
                table: "CuocTroChuyens");

            migrationBuilder.DropColumn(
                name: "NhanVienPhuTrachId",
                table: "CuocTroChuyens");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "CuocTroChuyens");
        }
    }
}
