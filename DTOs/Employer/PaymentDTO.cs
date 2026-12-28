
namespace NexorHire.DTOs.Employer
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }

        public int SubscriptionId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "INR";

        public string PaymentStatus { get; set; } = string.Empty;

        public string? PaymentMethod { get; set; }

        public string? TransactionReference { get; set; }

        public DateTime PaymentDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

