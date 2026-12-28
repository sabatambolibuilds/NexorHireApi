
using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Candidate
{
    public class UpdateCandidateDTO
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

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

        [Range(1900, 2200)]
        public int? GraduationYear { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal? ExperienceYears { get; set; }

        [StringLength(100)]
        public string? CurrentJobTitle { get; set; }

        [StringLength(100)]
        public string? PreferredJobLocation { get; set; }
    }
}
