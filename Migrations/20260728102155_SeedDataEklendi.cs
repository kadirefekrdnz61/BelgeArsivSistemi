using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proje.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BelgeTurleri",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Dilekçe" },
                    { 2, "Teknik Rapor" }
                });

            migrationBuilder.InsertData(
                table: "Birimler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Yazılım Geliştirme" },
                    { 2, "İnsan Kaynakları" }
                });

            migrationBuilder.InsertData(
                table: "Etiketler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Acil" },
                    { 2, "Önemli" }
                });

            migrationBuilder.InsertData(
                table: "Roller",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Kullanıcı" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Birimler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Birimler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Etiketler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Etiketler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
