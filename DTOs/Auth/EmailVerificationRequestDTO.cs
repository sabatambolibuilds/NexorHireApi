using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Auth;

public sealed class EmailVerificationRequestDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;
}
