
using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Candidate
{
    public class JobApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int CandidateId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        public string? CoverLetter { get; set; }
    }
}

