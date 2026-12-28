namespace NexorHire.Controllers;

using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Auth;
using NexorHire.Interfaces;

[ApiController]
[Route("api/[controller]")]
public sealed class OTPController(IOTPService otpService) : ControllerBase
{
    /// <summary>Generates an email-verification OTP for an unverified account.</summary>
    [HttpPost("send-verification")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendVerificationCode(
        EmailVerificationRequestDTO request,
        CancellationToken cancellationToken)
    {
        var sent = await otpService.SendVerificationCodeAsync(
            request.Email,
            cancellationToken);

        if (!sent)
        {
            return NotFound(new
            {
                message = "The email could not be found or is already verified."
            });
        }

        return Accepted(new
        {
            message = "OTP generated. In Development, inspect application logs; no email was sent."
        });
    }

    /// <summary>Verifies an email-verification OTP.</summary>
    [HttpPost("verify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail(
        OTPVerificationDTO request,
        CancellationToken cancellationToken)
    {
        var verified = await otpService.VerifyEmailAsync(
            request,
            cancellationToken);

        if (!verified)
        {
            return BadRequest(new
            {
                message = "The OTP is invalid, expired, already used, or the email is unavailable."
            });
        }

        return Ok(new
        {
            message = "Email verification succeeded."
        });
    }

    /// <summary>Regenerates an email-verification OTP subject to cooldown rules.</summary>
    [HttpPost("resend")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResendVerificationCode(
        EmailVerificationRequestDTO request,
        CancellationToken cancellationToken)
    {
        var sent = await otpService.ResendVerificationCodeAsync(
            request.Email,
            cancellationToken);

        if (!sent)
        {
            return NotFound(new
            {
                message = "The email could not be found or is already verified."
            });
        }

        return Accepted(new
        {
            message = "OTP regenerated. In Development, inspect application logs; no email was sent."
        });
    }
}
