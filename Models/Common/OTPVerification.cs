using NexorHire.Enums;

namespace NexorHire.Models.Common;

public sealed class OTPVerification
{
    public int OTPVerificationId { get; set; }

    public int UserId { get; set; }

    public string Purpose { get; set; } = nameof(OTPPurpose.EmailVerification);

    public string CodeHash { get; set; } = string.Empty;

    public string CodeSalt { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? UsedAtUtc { get; set; }

    public int FailedAttempts { get; set; }
}
