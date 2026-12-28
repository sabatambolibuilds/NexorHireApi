namespace NexorHire.DTOs.Application
{
    public class ApplicationHistoryDTO
    {
        public int JobApplicationId { get; set; }
        public int JobId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public DateTime AppliedAt { get; set; }
    }
}
