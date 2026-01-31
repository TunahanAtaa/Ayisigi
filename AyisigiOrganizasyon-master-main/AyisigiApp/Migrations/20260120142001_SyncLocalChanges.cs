using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AyisigiApp.Migrations
{
    /// <inheritdoc />
    public partial class SyncLocalChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "705af51f-5029-43a3-b2a3-543664f33d2f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c885b57d-a9f5-4196-877a-8014160dafb5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fee339cc-570a-47a9-ab11-fab140ce684c");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "705af51f-5029-43a3-b2a3-543664f33d2f", null, "User", "USER" },
                    { "c885b57d-a9f5-4196-877a-8014160dafb5", null, "Editor", "EDITOR" },
                    { "fee339cc-570a-47a9-ab11-fab140ce684c", null, "Admin", "ADMIN" }
                });
        }
    }
}
