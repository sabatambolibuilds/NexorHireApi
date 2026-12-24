namespace NexorHire.DTOs.Application
{
    public class ApplicationStatusDTO
    {
        public int JobApplicationId { get; set; }
        public int JobId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
    }
}
