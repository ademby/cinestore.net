using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CineStore.Migrations
{
    /// <inheritdoc />
    public partial class solving_error : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -1034851890);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -623685734);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -512987896);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 78420128);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1653991301);

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "GenreId", "ImageFile", "Name", "ReleaseDate", "Stock" },
                values: new object[,]
                {
                    { -5, null, null, "A Gazawi Story (JSON Seed)", null, null },
                    { -4, null, null, "Souqout Al-Andalos (JSON Seed)", null, null },
                    { -3, null, null, "Al-Qadisiya (JSON Seed)", null, null },
                    { -2, null, null, "Omar Al-Mokhtar (JSON Seed)", null, null },
                    { -1, null, null, "Ar-Risela (JSON Seed)", null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -5);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -3);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: -1);

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "GenreId", "ImageFile", "Name", "ReleaseDate", "Stock" },
                values: new object[,]
                {
                    { -1034851890, null, null, "A Gazawi Story (JSON Seed)", null, null },
                    { -623685734, null, null, "Souqout Al-Andalos (JSON Seed)", null, null },
                    { -512987896, null, null, "Omar Al-Mokhtar (JSON Seed)", null, null },
                    { 78420128, null, null, "Ar-Risela (JSON Seed)", null, null },
                    { 1653991301, null, null, "Al-Qadisiya (JSON Seed)", null, null }
                });
        }
    }
}
