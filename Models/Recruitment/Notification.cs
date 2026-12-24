using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Recruitment;

public sealed class Notification
{
    public int NotificationId { get; set; }
    public int UserId { get; set; }
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(1000)] public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
