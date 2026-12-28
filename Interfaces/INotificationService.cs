using NexorHire.DTOs.Notification;

namespace NexorHire.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationResponseDTO>> GetAllAsync(int userId, CancellationToken cancellationToken = default);
    Task<NotificationResponseDTO?> GetAsync(int userId, int notificationId, CancellationToken cancellationToken = default);
    Task<bool> MarkReadAsync(int userId, int notificationId, CancellationToken cancellationToken = default);
    Task<int> MarkAllReadAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int userId, int notificationId, CancellationToken cancellationToken = default);
}
