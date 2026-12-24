using NexorHire.Helpers;
using NexorHire.Interfaces;
using NexorHire.Models.Common;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;

namespace NexorHire.Services;

public sealed class TokenService(JwtHelper jwtHelper, ApplicationDbContext dbContext) : ITokenService
{
    public string GenerateToken(ApplicationUser user)
    {
        return jwtHelper.GenerateToken(user);
    }

    public async Task<(string AccessToken, string RefreshToken)> CreateSessionAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        dbContext.LoginSessions.Add(new LoginSession { UserId = user.UserId, RefreshTokenHash = Hash(refreshToken), ExpiresAtUtc = DateTime.UtcNow.AddDays(30) });
        await dbContext.SaveChangesAsync(cancellationToken);
        return (GenerateToken(user), refreshToken);
    }

    public async Task<(string AccessToken, string RefreshToken)?> RefreshSessionAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var session = await dbContext.LoginSessions.SingleOrDefaultAsync(x => x.RefreshTokenHash == Hash(refreshToken) && x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);
        if (session is null) return null;
        var user = await dbContext.ApplicationUsers.SingleOrDefaultAsync(x => x.UserId == session.UserId, cancellationToken);
        if (user is null) return null;
        session.RevokedAtUtc = DateTime.UtcNow;
        var next = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        dbContext.LoginSessions.Add(new LoginSession { UserId = user.UserId, RefreshTokenHash = Hash(next), ExpiresAtUtc = DateTime.UtcNow.AddDays(30) });
        await dbContext.SaveChangesAsync(cancellationToken);
        return (GenerateToken(user), next);
    }

    public async Task<bool> RevokeSessionAsync(int userId, string refreshToken, CancellationToken cancellationToken = default) =>
        await dbContext.LoginSessions.Where(x => x.UserId == userId && x.RefreshTokenHash == Hash(refreshToken) && x.RevokedAtUtc == null).ExecuteUpdateAsync(x => x.SetProperty(s => s.RevokedAtUtc, DateTime.UtcNow), cancellationToken) > 0;

    public Task RevokeAllSessionsAsync(int userId, CancellationToken cancellationToken = default) =>
        dbContext.LoginSessions.Where(x => x.UserId == userId && x.RevokedAtUtc == null).ExecuteUpdateAsync(x => x.SetProperty(s => s.RevokedAtUtc, DateTime.UtcNow), cancellationToken);

    private static string Hash(string value) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
