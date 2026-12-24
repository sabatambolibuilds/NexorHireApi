namespace NexorHire.Interfaces;

using NexorHire.DTOs.Auth;

public interface IOTPService
{
    Task<bool> SendVerificationCodeAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> VerifyEmailAsync(
        OTPVerificationDTO request,
        CancellationToken cancellationToken = default);

    Task<bool> ResendVerificationCodeAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task RequestPasswordResetCodeAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> ResetPasswordAsync(
        ResetPasswordDTO request,
        CancellationToken cancellationToken = default);
}
