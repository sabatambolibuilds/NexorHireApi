
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Auth;
using NexorHire.Interfaces;
using NexorHire.Models.Common;
using NexorHire.Validators;

namespace NexorHire.Services;

public sealed class AuthService(
    ApplicationDbContext dbContext,
    IPasswordHasher<ApplicationUser> passwordHasher,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<ApplicationUser> RegisterAsync(RegisterDTO request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (!AuthValidator.IsStrongPassword(request.Password))
        {
            throw new ArgumentException(
                "Password must be at least 8 characters and contain uppercase, lowercase, and numeric characters.",
                nameof(request.Password));
        }

        var role = request.Role.Trim();

        if (role != "Candidate" && role != "Employer")
        {
            throw new ArgumentException(
                "Only Candidate and Employer registration is allowed.",
                nameof(request.Role));
        }

        var emailExists = await dbContext.ApplicationUsers
            .AnyAsync(user => user.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Role = role,
            IsEmailVerified = false
        };

        user.PasswordHash = passwordHasher.HashPassword(
            user, request.Password);

        dbContext.ApplicationUsers.Add(user);
        await dbContext.SaveChangesAsync();

        return user;
    }

    public async Task<ApplicationUser?> LoginAsync(LoginDTO request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await dbContext.ApplicationUsers
            .SingleOrDefaultAsync(candidate => candidate.Email == email);

        if (user is null)
        {
            logger.LogDebug("Authentication lookup failed for a non-existent user.");
            return null;
        }

        var verificationResult = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            logger.LogDebug("Password verification failed for an existing user.");
            return null;
        }

        return user;
    }
}
