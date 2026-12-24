using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Auth;
using NexorHire.Enums;
using NexorHire.Interfaces;

namespace NexorHire.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(
    IAuthService authService,
    ITokenService tokenService,
    IOTPService otpService) : ControllerBase
{
    /// <summary>Registers a candidate account and returns access and refresh tokens.</summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterDTO request)
    {
        var user = await authService.RegisterAsync(request);
        var session = await tokenService.CreateSessionAsync(user);

        return Created(string.Empty, new
        {
            token = session.AccessToken,
            refreshToken = session.RefreshToken,
            user = new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.Role,
                user.IsEmailVerified,
                user.CreatedAt
            }
        });
    }

    /// <summary>Authenticates a user and returns access and refresh tokens.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDTO request)
    {
        var user = await authService.LoginAsync(request);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var session = await tokenService.CreateSessionAsync(user);

        return Ok(new
        {
            token = session.AccessToken,
            refreshToken = session.RefreshToken,
            user = new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.Role,
                user.IsEmailVerified,
                user.CreatedAt
            }
        });
    }

    /// <summary>Rotates a valid refresh token and returns a new token pair.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(RefreshTokenDTO request, CancellationToken cancellationToken)
    {
        var session = await tokenService.RefreshSessionAsync(request.RefreshToken, cancellationToken);
        return session is null ? Unauthorized() : Ok(new { token = session.Value.AccessToken, refreshToken = session.Value.RefreshToken });
    }

    /// <summary>Revokes the authenticated user's refresh token.</summary>
    [Authorize]
    [HttpPost("revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(RefreshTokenDTO request, CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await tokenService.RevokeSessionAsync(userId, request.RefreshToken, cancellationToken) ? NoContent() : NotFound();
    }

    /// <summary>Requests a password-reset OTP without revealing account existence.</summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordDTO request,
        CancellationToken cancellationToken)
    {
        await otpService.RequestPasswordResetCodeAsync(
            request.Email,
            cancellationToken);

        return Accepted(new
        {
            message = "If an account exists for this email, a password reset OTP has been generated."
        });
    }

    /// <summary>Resets a user's password using a valid password-reset OTP.</summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordDTO request,
        CancellationToken cancellationToken)
    {
        var reset = await otpService.ResetPasswordAsync(
            request,
            cancellationToken);

        if (!reset)
        {
            return BadRequest(new
            {
                message = "The password reset request is invalid, expired, already used, or the password is not valid."
            });
        }

        return Ok(new
        {
            message = "Password reset succeeded."
        });
    }

    /// <summary>Returns the authenticated user's JWT identity claims.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            FullName = User.FindFirstValue(ClaimTypes.Name),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }

    /// <summary>Verifies that the authenticated user satisfies the Candidate policy.</summary>
    [Authorize(Policy = nameof(UserRole.Candidate))]
    [HttpGet("candidate-access")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetCandidateAccess()
    {
        return Ok(new
        {
            Message = "Candidate authorization succeeded."
        });
    }
}
