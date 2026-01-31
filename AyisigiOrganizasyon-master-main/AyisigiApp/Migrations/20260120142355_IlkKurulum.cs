using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AyisigiApp.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0503029d-e2ab-4e09-96a5-e695db18219b");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5c2304e0-0657-468f-bcf2-a4c7c369a9b6");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7cf099ff-3e4f-4f02-8f3d-8fa9d0496d99");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2576b506-3eca-4133-8bbe-6f896b47fdbf", null, "Editor", "EDITOR" },
                    { "32581e78-a556-44cc-a6dc-9a41e898a86e", null, "Admin", "ADMIN" },
                    { "ea430a9f-dd34-4edf-b98b-8e23d5363d40", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2576b506-3eca-4133-8bbe-6f896b47fdbf");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "32581e78-a556-44cc-a6dc-9a41e898a86e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ea430a9f-dd34-4edf-b98b-8e23d5363d40");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0503029d-e2ab-4e09-96a5-e695db18219b", null, "Editor", "EDITOR" },
                    { "5c2304e0-0657-468f-bcf2-a4c7c369a9b6", null, "Admin", "ADMIN" },
                    { "7cf099ff-3e4f-4f02-8f3d-8fa9d0496d99", null, "User", "USER" }
                });
        }
    }
}
