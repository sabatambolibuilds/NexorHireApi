
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexorHire.Models.Employer
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int SubscriptionId { get; set; }

        [ForeignKey(nameof(SubscriptionId))]
        public Subscription Subscription { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000000)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "INR";

        [Required]
        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        [StringLength(150)]
        public string? TransactionReference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
