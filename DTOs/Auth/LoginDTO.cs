using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Auth;

public sealed class LoginDTO
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public sealed class RefreshTokenDTO
{
    [Required] public string RefreshToken { get; set; } = string.Empty;
}
