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