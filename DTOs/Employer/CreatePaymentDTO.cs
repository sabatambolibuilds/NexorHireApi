
using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Employer
{
    public class CreatePaymentDTO
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int SubscriptionId { get; set; }

        [Required]
        [Range(0.01, 100000000)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "INR";

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        [StringLength(150)]
        public string? TransactionReference { get; set; }
    }
}
