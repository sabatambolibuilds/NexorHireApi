using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Auth;

public sealed class OTPVerificationDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{6}$")]
    public string Code { get; set; } = string.Empty;
}
