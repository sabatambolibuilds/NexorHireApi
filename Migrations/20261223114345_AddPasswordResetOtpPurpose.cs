using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexorHire.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordResetOtpPurpose : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "OTPVerifications",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "EmailVerification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "OTPVerifications");
        }
    }
}
