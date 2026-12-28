using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Notification;
using NexorHire.Interfaces;

namespace NexorHire.Services;

public sealed class NotificationService(ApplicationDbContext dbContext) : INotificationService
{
    public async Task<IReadOnlyList<NotificationResponseDTO>> GetAllAsync(int userId, CancellationToken cancellationToken = default) =>
        await dbContext.Notifications.AsNoTracking().Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAtUtc).Select(x => new NotificationResponseDTO(x.NotificationId, x.Title, x.Message, x.IsRead, x.CreatedAtUtc)).ToListAsync(cancellationToken);

    public async Task<NotificationResponseDTO?> GetAsync(int userId, int notificationId, CancellationToken cancellationToken = default) =>
        await dbContext.Notifications.AsNoTracking().Where(x => x.UserId == userId && x.NotificationId == notificationId).Select(x => new NotificationResponseDTO(x.NotificationId, x.Title, x.Message, x.IsRead, x.CreatedAtUtc)).SingleOrDefaultAsync(cancellationToken);

    public async Task<bool> MarkReadAsync(int userId, int notificationId, CancellationToken cancellationToken = default) =>
        await dbContext.Notifications.Where(x => x.UserId == userId && x.NotificationId == notificationId).ExecuteUpdateAsync(x => x.SetProperty(n => n.IsRead, true), cancellationToken) > 0;

    public Task<int> MarkAllReadAsync(int userId, CancellationToken cancellationToken = default) =>
        dbContext.Notifications.Where(x => x.UserId == userId && !x.IsRead).ExecuteUpdateAsync(x => x.SetProperty(n => n.IsRead, true), cancellationToken);

    public async Task<bool> DeleteAsync(int userId, int notificationId, CancellationToken cancellationToken = default) =>
        await dbContext.Notifications.Where(x => x.UserId == userId && x.NotificationId == notificationId).ExecuteDeleteAsync(cancellationToken) > 0;
}
