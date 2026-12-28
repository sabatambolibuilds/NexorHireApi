
using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Candidate
{
    public class SavedJob
    {
        [Key]
        public int SavedJobId { get; set; }

        [Required]
        public int CandidateId { get; set; }

        [Required]
        public int JobId { get; set; }

        public DateTime SavedAt { get; set; } = DateTime.UtcNow;
    }
}

