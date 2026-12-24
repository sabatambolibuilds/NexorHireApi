namespace NexorHire.Repositories.Implementations;

using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.Models.Common;
using NexorHire.Repositories.Interfaces;

public sealed class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public Task<ApplicationUser?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return dbContext.ApplicationUsers
            .AsNoTracking()
            .SingleOrDefaultAsync(
                user => user.Email == email,
                cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return dbContext.ApplicationUsers
            .AnyAsync(
                user => user.Email == email,
                cancellationToken);
    }
}
