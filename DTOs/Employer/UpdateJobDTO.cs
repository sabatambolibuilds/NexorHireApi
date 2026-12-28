
using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Employer
{
    public class UpdateJobDTO
    {
        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string JobTitle { get; set; } = string.Empty;

        [Required]
        public string JobDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(50)]
        public string? EmploymentType { get; set; }

        [Range(0, 100000000)]
        public decimal? Salary { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int EmployerId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

