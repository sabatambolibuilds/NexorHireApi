
namespace NexorHire.DTOs.Candidate
{
    public class ResumeDTO
    {
        public int ResumeId { get; set; }
        public int CandidateId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? ContentType { get; set; }
        public long FileSize { get; set; }
        public bool IsDefault { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}

