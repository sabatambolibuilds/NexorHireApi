
namespace NexorHire.DTOs.Employer
{
    public class EmployerDTO
    {
        public int EmployerId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? Designation { get; set; }

        public string? Department { get; set; }

        public string? ProfileDescription { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
