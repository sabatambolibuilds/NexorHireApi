using NexorHire.DTOs.Auth;
using NexorHire.Models.Common;

namespace NexorHire.Interfaces;

public interface IAuthService
{
    Task<ApplicationUser> RegisterAsync(RegisterDTO request);

    Task<ApplicationUser?> LoginAsync(LoginDTO request);
}
