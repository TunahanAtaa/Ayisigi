using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AyisigiApp.Migrations
{
    /// <inheritdoc />
    public partial class Cozum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0b119fdf-845e-4d8d-825d-8609d7545ec1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "42692b34-45ad-48fb-a706-20630a1c1c56");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "de7da786-03bb-406c-b281-b1f355d8595e");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "0b119fdf-845e-4d8d-825d-8609d7545ec1", null, "User", "USER" },
                    { "42692b34-45ad-48fb-a706-20630a1c1c56", null, "Editor", "EDITOR" },
                    { "de7da786-03bb-406c-b281-b1f355d8595e", null, "Admin", "ADMIN" }
                });
        }
    }
}
