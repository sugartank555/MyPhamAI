using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyPhamAI.Migrations
{
    /// <inheritdoc />
    public partial class ThemThanhPhanThuVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ThanhPhans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThanhPhan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThanhPhans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SanPhamThanhPhans",
                columns: table => new
                {
                    SanPhamId = table.Column<int>(type: "int", nullable: false),
                    ThanhPhanId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhamThanhPhans", x => new { x.SanPhamId, x.ThanhPhanId });
                    table.ForeignKey(
                        name: "FK_SanPhamThanhPhans_SanPhams_SanPhamId",
                        column: x => x.SanPhamId,
                        principalTable: "SanPhams",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SanPhamThanhPhans_ThanhPhans_ThanhPhanId",
                        column: x => x.ThanhPhanId,
                        principalTable: "ThanhPhans",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "ThanhPhans",
                columns: new[] { "Id", "MoTa", "TenThanhPhan" },
                values: new object[,]
                {
                    { 1, "Làm sáng và hỗ trợ hàng rào bảo vệ da.", "Niacinamide" },
                    { 2, "Dưỡng ẩm đa tầng và lâu dài.", "Axit hyaluronic" },
                    { 3, "Bổ sung và củng cố hàng rào da.", "Ceramide" },
                    { 4, "Làm dịu làn da mỏng manh, căng thẳng.", "Panthenol" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SanPhamThanhPhans_ThanhPhanId",
                table: "SanPhamThanhPhans",
                column: "ThanhPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_ThanhPhans_TenThanhPhan",
                table: "ThanhPhans",
                column: "TenThanhPhan",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SanPhamThanhPhans");

            migrationBuilder.DropTable(
                name: "ThanhPhans");
        }
    }
}
