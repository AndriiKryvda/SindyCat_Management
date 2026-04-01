using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class ScreenshotInDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScreenshotPath",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "ScreenshotContentType",
                table: "Orders",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ScreenshotData",
                table: "Orders",
                type: "bytea",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScreenshotContentType",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ScreenshotData",
                table: "Orders");

            migrationBuilder.AddColumn<string>(
                name: "ScreenshotPath",
                table: "Orders",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
