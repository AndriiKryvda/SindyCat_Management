using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCommitmentIsArchived : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Commitments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2b$10$FG3X2bbCrQ0dUUJ4r2YX9eAbvL1AkbZR.tWEC8FWPPWoxXXaN7Dvu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Commitments");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$11XjhxMcQJDEBftgRaBwduCpSA7x5Xb86ikhm6Ceq0XYjB8MsQn9O");
        }
    }
}
