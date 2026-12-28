
using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Candidate
{
    public class Candidate
    {
        [Key]
        public int CandidateId { get; set; }

        [Required, StringLength(450)]
        public string UserId { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(15)]
        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(150)]
        public string? Education { get; set; }

        [StringLength(150)]
        public string? University { get; set; }

        public int? GraduationYear { get; set; }

        public decimal? ExperienceYears { get; set; }

        [StringLength(100)]
        public string? CurrentJobTitle { get; set; }

        [StringLength(100)]
        public string? PreferredJobLocation { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();

        public ICollection<Resume> Resumes { get; set; } = new List<Resume>();

        public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();

        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
