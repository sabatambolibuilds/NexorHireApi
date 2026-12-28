
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NexorHire.Enums;

namespace NexorHire.Models.Employer
{
    public class SubscriptionPlan
    {
        [Key]
        public int SubscriptionPlanId { get; set; }

        [Required]
        [StringLength(50)]
        public string PlanName { get; set; } = string.Empty;

        [Required]
        public SubscriptionType SubscriptionType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Range(1, 365)]
        public int DurationInDays { get; set; } = 30;

        public int JobPostingLimit { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

