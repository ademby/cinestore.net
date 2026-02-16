using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CineStore.Migrations
{
    /// <inheritdoc />
    public partial class A_More_Logical_Schema_part2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("1cd8ab98-6324-430a-a0ed-a5fbb6a26068"), "Historical" },
                    { new Guid("5a585313-13a8-4501-8f37-223f13a258b6"), "Documentary" },
                    { new Guid("6940a701-dedd-4350-9ed7-b701a8b64d74"), "Educational" },
                    { new Guid("d88e27c8-ec28-4e51-ab35-ba69a677f00b"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "MembershipTypes",
                columns: new[] { "Id", "DiscountRate", "DurationInMonth", "Name", "SignUpFee" },
                values: new object[,]
                {
                    { 1, 0, 0, "Basic", 0 },
                    { 2, 10, 1, "Geek", 30 },
                    { 3, 15, 3, "Monster", 90 },
                    { 4, 20, 12, "Legend", 300 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "MembershipTypeId", "Name", "isSubscribed" },
                values: new object[,]
                {
                    { 1, 1, "John Smith", false },
                    { 2, 2, "Mary Williams", true },
                    { 3, 4, "Peter Jones", true },
                    { 4, 3, "James Johnson", true }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "GenreId", "ImageFile", "Name", "ReleaseDate", "Stock" },
                values: new object[,]
                {
                    { 1, new Guid("1cd8ab98-6324-430a-a0ed-a5fbb6a26068"), "860_le_message_1976.jpg", "Ar-Risela", new DateOnly(1976, 7, 8), 12 },
                    { 2, new Guid("5a585313-13a8-4501-8f37-223f13a258b6"), "omarAlMokhtar.jpg", "Omar Al-Mokhtar", new DateOnly(1981, 4, 17), 2 },
                    { 3, new Guid("6940a701-dedd-4350-9ed7-b701a8b64d74"), "alqadisiya.jpg", "Al-Qadisiya ", new DateOnly(1981, 7, 13), 0 },
                    { 4, new Guid("d88e27c8-ec28-4e51-ab35-ba69a677f00b"), "othman.jpg", "Ghazi Othman", new DateOnly(2019, 11, 20), 30 },
                    { 5, new Guid("1cd8ab98-6324-430a-a0ed-a5fbb6a26068"), "Ertugrul.jpg", "Ghazi Ertugrul", new DateOnly(2014, 12, 10), 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("1cd8ab98-6324-430a-a0ed-a5fbb6a26068"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("5a585313-13a8-4501-8f37-223f13a258b6"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("6940a701-dedd-4350-9ed7-b701a8b64d74"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("d88e27c8-ec28-4e51-ab35-ba69a677f00b"));

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
