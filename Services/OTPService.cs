namespace NexorHire.Services;

using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Auth;
using NexorHire.Enums;
using NexorHire.Interfaces;
using NexorHire.Models.Common;
using NexorHire.Validators;

public sealed class OTPService(
    ApplicationDbContext dbContext,
    IEmailService emailService,
    IPasswordHasher<ApplicationUser> passwordHasher,
    IMemoryCache memoryCache,
    ITokenService tokenService) : IOTPService
{
    private const int OtpLifetimeMinutes = 5;
    private const int OtpRequestCooldownSeconds = 60;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int HashIterations = 100_000;
    private const int MaximumFailedAttempts = 5;

    public Task<bool> ResendVerificationCodeAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return CreateAndSendCodeAsync(
            email,
            OTPPurpose.EmailVerification,
            requireUnverified: true,
            enforceRateLimit: true,
            cancellationToken);
    }

    public async Task<bool> SendVerificationCodeAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await CreateAndSendCodeAsync(
            email,
            OTPPurpose.EmailVerification,
            requireUnverified: true,
            enforceRateLimit: false,
            cancellationToken);
    }

    public async Task RequestPasswordResetCodeAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(email);

        if (normalizedEmail.Length == 0)
        {
            return;
        }

        var userExists = await dbContext.ApplicationUsers
            .AnyAsync(
                candidate => candidate.Email == normalizedEmail,
                cancellationToken);

        if (userExists)
        {
            await CreateAndSendCodeAsync(
                normalizedEmail,
                OTPPurpose.PasswordReset,
                requireUnverified: false,
                enforceRateLimit: true,
                cancellationToken);
        }
    }

    public async Task<bool> ResetPasswordAsync(
        ResetPasswordDTO request,
        CancellationToken cancellationToken = default)
    {
        if (request is null
            || !AuthValidator.IsStrongPassword(request.NewPassword)
            || request.NewPassword != request.ConfirmPassword)
        {
            return false;
        }

        var normalizedEmail = NormalizeEmail(request.Email);

        if (normalizedEmail.Length == 0
            || string.IsNullOrWhiteSpace(request.Code)
            || request.Code.Length != 6)
        {
            return false;
        }

        await using var transaction = await dbContext.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var user = await dbContext.ApplicationUsers
            .SingleOrDefaultAsync(
                candidate => candidate.Email == normalizedEmail,
                cancellationToken);

        if (user is null)
        {
            return false;
        }

        var otp = await dbContext.OTPVerifications
            .Where(candidate =>
                candidate.UserId == user.UserId
                && candidate.Purpose == nameof(OTPPurpose.PasswordReset)
                && candidate.UsedAtUtc == null)
            .OrderByDescending(candidate => candidate.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null)
        {
            return false;
        }

        var now = DateTime.UtcNow;

        if (otp.ExpiresAtUtc <= now
            || otp.FailedAttempts >= MaximumFailedAttempts)
        {
            otp.UsedAtUtc = now;
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return false;
        }

        if (!VerifyCode(request.Code, otp.CodeHash, otp.CodeSalt))
        {
            otp.FailedAttempts++;

            if (otp.FailedAttempts >= MaximumFailedAttempts)
            {
                otp.UsedAtUtc = now;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return false;
        }

        otp.UsedAtUtc = now;
        user.PasswordHash = passwordHasher.HashPassword(
            user,
            request.NewPassword);

        await tokenService.RevokeAllSessionsAsync(user.UserId, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> VerifyEmailAsync(
        OTPVerificationDTO request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return false;
        }

        var normalizedEmail = NormalizeEmail(request.Email);

        if (normalizedEmail.Length == 0
            || string.IsNullOrWhiteSpace(request.Code)
            || request.Code.Length != 6)
        {
            return false;
        }

        await using var transaction = await dbContext.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var user = await dbContext.ApplicationUsers
            .SingleOrDefaultAsync(
                candidate => candidate.Email == normalizedEmail,
                cancellationToken);

        if (user is null || user.IsEmailVerified)
        {
            return false;
        }

        var otp = await dbContext.OTPVerifications
            .Where(candidate =>
                candidate.UserId == user.UserId
                && candidate.Purpose == nameof(OTPPurpose.EmailVerification)
                && candidate.UsedAtUtc == null)
            .OrderByDescending(candidate => candidate.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null)
        {
            return false;
        }

        var now = DateTime.UtcNow;

        if (otp.ExpiresAtUtc <= now
            || otp.FailedAttempts >= MaximumFailedAttempts)
        {
            otp.UsedAtUtc = now;
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return false;
        }

        var isValid = VerifyCode(
            request.Code,
            otp.CodeHash,
            otp.CodeSalt);

        if (!isValid)
        {
            otp.FailedAttempts++;

            if (otp.FailedAttempts >= MaximumFailedAttempts)
            {
                otp.UsedAtUtc = now;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return false;
        }

        otp.UsedAtUtc = now;
        user.IsEmailVerified = true;

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    private async Task<bool> CreateAndSendCodeAsync(
        string email,
        OTPPurpose purpose,
        bool requireUnverified,
        bool enforceRateLimit,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = NormalizeEmail(email);

        if (normalizedEmail.Length == 0)
        {
            return false;
        }

        var user = await dbContext.ApplicationUsers
            .SingleOrDefaultAsync(
                candidate => candidate.Email == normalizedEmail,
                cancellationToken);

        if (user is null || (requireUnverified && user.IsEmailVerified))
        {
            return false;
        }

        var now = DateTime.UtcNow;
        var purposeName = purpose.ToString();
        var rateLimitKey = $"otp-request:{purposeName}:{user.UserId}";

        if (enforceRateLimit && memoryCache.TryGetValue(rateLimitKey, out _))
        {
            return false;
        }

        await dbContext.OTPVerifications
            .Where(otp =>
                otp.UserId == user.UserId
                && otp.Purpose == purposeName
                && otp.UsedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(otp => otp.UsedAtUtc, now),
                cancellationToken);

        var code = GenerateCode();
        var salt = RandomNumberGenerator.GetBytes(SaltSize);

        dbContext.OTPVerifications.Add(new OTPVerification
        {
            UserId = user.UserId,
            Purpose = purposeName,
            CodeHash = Convert.ToBase64String(HashCode(code, salt)),
            CodeSalt = Convert.ToBase64String(salt),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(OtpLifetimeMinutes)
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        await emailService.SendVerificationCodeAsync(
            normalizedEmail,
            code,
            cancellationToken);

        if (enforceRateLimit)
        {
            memoryCache.Set(
                rateLimitKey,
                true,
                TimeSpan.FromSeconds(OtpRequestCooldownSeconds));
        }

        return true;
    }

    private static string NormalizeEmail(string email)
    {
        return string.IsNullOrWhiteSpace(email)
            ? string.Empty
            : email.Trim().ToLowerInvariant();
    }

    private static string GenerateCode()
    {
        return RandomNumberGenerator
            .GetInt32(0, 1_000_000)
            .ToString("D6");
    }

    private static byte[] HashCode(string code, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(code),
            salt,
            HashIterations,
            HashAlgorithmName.SHA256,
            HashSize);
    }

    private static bool VerifyCode(
        string code,
        string encodedHash,
        string encodedSalt)
    {
        try
        {
            var expectedHash = Convert.FromBase64String(encodedHash);
            var salt = Convert.FromBase64String(encodedSalt);
            var actualHash = HashCode(code, salt);

            return CryptographicOperations.FixedTimeEquals(
                actualHash,
                expectedHash);
        }
        catch (FormatException)
        {
            return false;

        }
    }
}
