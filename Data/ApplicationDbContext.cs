
using Microsoft.EntityFrameworkCore;
using NexorHire.Models.Employer;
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

        // Employer Module
        public DbSet<Employer> Employers { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Job> Jobs { get; set; } = null!;
        public DbSet<Subscription> Subscriptions { get; set; } = null!;
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;

        // Candidate Module
        public DbSet<Resume> Resumes { get; set; } = null!;

        public DbSet<CandidateSkill> CandidateSkills { get; set; } = null!;

        public DbSet<JobApplication> JobApplications { get; set; } = null!;

        public DbSet<SavedJob> SavedJobs { get; set; } = null!;

        // Employer email must be unique
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employer>()
                .HasIndex(e => e.Email)
                .IsUnique();
        }
    }
}
