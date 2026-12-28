using NexorHire.Models.Candidate;

using System.ComponentModel.DataAnnotations;

namespace NexorHireApi.Models.Candidate
{
    public class Candidate
    {
        [Key]
        public int CandidateId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(1000)]
        public string? Summary { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<CandidateSkill> CandidateSkills { get; set; }
            = new List<CandidateSkill>();

        public ICollection<Resume> Resumes { get; set; }
            = new List<Resume>();

        public ICollection<JobApplication> JobApplications { get; set; }
            = new List<JobApplication>();

        public ICollection<SavedJob> SavedJobs { get; set; }
            = new List<SavedJob>();
    }
}
