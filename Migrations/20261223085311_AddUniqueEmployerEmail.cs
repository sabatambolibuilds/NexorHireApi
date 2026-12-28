using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexorHire.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueEmployerEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Employers_Email",
                table: "Employers",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Employers_Email",
                table: "Employers");
        }
    }
}
