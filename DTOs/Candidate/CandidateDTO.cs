
namespace NexorHire.DTOs.Candidate
{
    public class CandidateDTO
    {
        public int CandidateId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Education { get; set; }
        public string? University { get; set; }
        public int? GraduationYear { get; set; }
        public decimal? ExperienceYears { get; set; }
        public string? CurrentJobTitle { get; set; }
        public string? PreferredJobLocation { get; set; }
        public List<string> Skills { get; set; } = new();
    }
}
