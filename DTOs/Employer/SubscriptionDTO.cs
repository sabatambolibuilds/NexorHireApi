
namespace NexorHire.DTOs.Employer
{
    public class SubscriptionDTO
    {
        public int SubscriptionId { get; set; }

        public int EmployerId { get; set; }

        public int SubscriptionPlanId { get; set; }

        public string PlanName { get; set; } = string.Empty;

        public string SubscriptionType { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int DurationInDays { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}

