using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AyisigiApp.Migrations
{
    /// <inheritdoc />
    public partial class SyncPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "27df2d9e-2150-439f-8233-e977636d77af");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ca247c9b-dea6-41e6-8173-e89808aaa170");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f1c36381-b7af-4bf0-8dae-5af030948789");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "27df2d9e-2150-439f-8233-e977636d77af", null, "Editor", "EDITOR" },
                    { "ca247c9b-dea6-41e6-8173-e89808aaa170", null, "Admin", "ADMIN" },
                    { "f1c36381-b7af-4bf0-8dae-5af030948789", null, "User", "USER" }
                });
        }
    }
}
