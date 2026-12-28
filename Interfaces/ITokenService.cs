using NexorHire.Models.Common;

namespace NexorHire.Interfaces;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
    Task<(string AccessToken, string RefreshToken)> CreateSessionAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task<(string AccessToken, string RefreshToken)?> RefreshSessionAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<bool> RevokeSessionAsync(int userId, string refreshToken, CancellationToken cancellationToken = default);
    Task RevokeAllSessionsAsync(int userId, CancellationToken cancellationToken = default);
}
