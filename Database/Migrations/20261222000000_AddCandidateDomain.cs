using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NexorHire.Data;

#nullable disable

namespace NexorHire.Database.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261222000000_AddCandidateDomain")]
    public partial class AddCandidateDomain : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Candidates",
                columns: table => new
                {
                    CandidateId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Education = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    University = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GraduationYear = table.Column<int>(type: "int", nullable: true),
                    ExperienceYears = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentJobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PreferredJobLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Candidates", candidate => candidate.CandidateId));

            migrationBuilder.CreateTable(
                name: "CandidateSkills",
                columns: table => new
                {
                    CandidateSkillId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    SkillName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProficiencyLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CandidateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateSkills", skill => skill.CandidateSkillId);
                    table.ForeignKey("FK_CandidateSkills_Candidates_CandidateId", skill => skill.CandidateId, "Candidates", "CandidateId", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    ResumeId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CandidateId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", resume => resume.ResumeId);
                    table.ForeignKey("FK_Resumes_Candidates_CandidateId", resume => resume.CandidateId, "Candidates", "CandidateId", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SavedJobs",
                columns: table => new
                {
                    SavedJobId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CandidateId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    SavedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedJobs", savedJob => savedJob.SavedJobId);
                    table.ForeignKey("FK_SavedJobs_Candidates_CandidateId", savedJob => savedJob.CandidateId, "Candidates", "CandidateId", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobApplications",
                columns: table => new
                {
                    JobApplicationId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CandidateId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CoverLetter = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", application => application.JobApplicationId);
                    table.ForeignKey("FK_JobApplications_Candidates_CandidateId", application => application.CandidateId, "Candidates", "CandidateId", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(name: "IX_Candidates_UserId", table: "Candidates", column: "UserId", unique: true);
            migrationBuilder.CreateIndex(name: "IX_CandidateSkills_CandidateId_SkillName", table: "CandidateSkills", columns: new[] { "CandidateId", "SkillName" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_Resumes_CandidateId_IsDefault", table: "Resumes", columns: new[] { "CandidateId", "IsDefault" });
            migrationBuilder.CreateIndex(name: "IX_SavedJobs_CandidateId_JobId", table: "SavedJobs", columns: new[] { "CandidateId", "JobId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_JobApplications_CandidateId_JobId", table: "JobApplications", columns: new[] { "CandidateId", "JobId" }, unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "CandidateSkills");
            migrationBuilder.DropTable(name: "Resumes");
            migrationBuilder.DropTable(name: "SavedJobs");
            migrationBuilder.DropTable(name: "JobApplications");
            migrationBuilder.DropTable(name: "Candidates");
        }
    }
}
