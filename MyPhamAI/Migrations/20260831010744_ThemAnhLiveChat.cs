using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPhamAI.Migrations
{
    /// <inheritdoc />
    public partial class ThemAnhLiveChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnhTinNhans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinNhanId = table.Column<int>(type: "int", nullable: false),
                    TenTepGoc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LoaiNoiDung = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DungLuong = table.Column<long>(type: "bigint", nullable: false),
                    DuongDanGoc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DuongDanThumbnail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnhTinNhans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnhTinNhans_TinNhans_TinNhanId",
                        column: x => x.TinNhanId,
                        principalTable: "TinNhans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnhTinNhans_TinNhanId",
                table: "AnhTinNhans",
                column: "TinNhanId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnhTinNhans");
        }
    }
}
