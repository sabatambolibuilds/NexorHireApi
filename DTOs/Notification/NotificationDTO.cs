namespace NexorHire.DTOs.Notification;

public sealed record NotificationResponseDTO(int NotificationId, string Title, string Message, bool IsRead, DateTime CreatedAtUtc);
