
namespace NexorHire.DTOs.Employer
{
    public class JobDTO
    {
        public int JobId { get; set; }

        public string JobTitle { get; set; } = string.Empty;

        public string JobDescription { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string? Location { get; set; }

        public string? EmploymentType { get; set; }

        public decimal? Salary { get; set; }

        public int? EmployerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; }
    }
}

