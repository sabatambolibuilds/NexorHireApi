using Microsoft.EntityFrameworkCore;
using NexorHire.Enums;
using NexorHire.Models.Common;
using NexorHire.Models.Recruitment;

namespace NexorHire.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        public DbSet<OTPVerification> OTPVerifications { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<JobSearchListing> JobSearchListings { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<LoginSession> LoginSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OTPVerification>()
                .Property(otp => otp.Purpose)
                .HasMaxLength(32)
                .HasDefaultValue(nameof(OTPPurpose.EmailVerification));
        }
    }
}
using Microsoft.EntityFrameworkCore;
using NexorHire.Models.Candidate;

namespace NexorHire.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Candidate Module
        public DbSet<Candidate> Candidates { get; set; }

        public DbSet<Resume> Resumes { get; set; }

        public DbSet<JobApplication> JobApplications { get; set; }

        public DbSet<SavedJob> SavedJobs { get; set; }

        public DbSet<CandidateSkill> CandidateSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Candidate>().HasIndex(candidate => candidate.UserId).IsUnique();
            modelBuilder.Entity<CandidateSkill>().HasIndex(skill => new { skill.CandidateId, skill.SkillName }).IsUnique();
            modelBuilder.Entity<SavedJob>().HasIndex(savedJob => new { savedJob.CandidateId, savedJob.JobId }).IsUnique();
            modelBuilder.Entity<JobApplication>().HasIndex(application => new { application.CandidateId, application.JobId }).IsUnique();
            modelBuilder.Entity<Resume>().HasIndex(resume => new { resume.CandidateId, resume.IsDefault });

            modelBuilder.Entity<CandidateSkill>().HasOne(skill => skill.Candidate)
                .WithMany(candidate => candidate.Skills).HasForeignKey(skill => skill.CandidateId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Resume>().HasOne(resume => resume.Candidate)
                .WithMany(candidate => candidate.Resumes).HasForeignKey(resume => resume.CandidateId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SavedJob>().HasOne(savedJob => savedJob.Candidate)
                .WithMany(candidate => candidate.SavedJobs).HasForeignKey(savedJob => savedJob.CandidateId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<JobApplication>().HasOne(application => application.Candidate)
                .WithMany(candidate => candidate.Applications).HasForeignKey(application => application.CandidateId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}