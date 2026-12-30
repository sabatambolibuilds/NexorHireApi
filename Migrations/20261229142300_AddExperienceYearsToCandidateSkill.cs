using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexorHire.Migrations
{
    /// <inheritdoc />
    public partial class AddExperienceYearsToCandidateSkill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExperienceYears",
                table: "CandidateSkills",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExperienceYears",
                table: "CandidateSkills");
        }
    }
}
