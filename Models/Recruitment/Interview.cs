using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Recruitment;

public sealed class Interview
{
    public int InterviewId { get; set; }
    public int CandidateUserId { get; set; }
    public int EmployerUserId { get; set; }
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    public DateTime ScheduledAtUtc { get; set; }
    [Required, MaxLength(500)] public string MeetingLink { get; set; } = string.Empty;
    [MaxLength(1000)] public string Notes { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Status { get; set; } = "Scheduled";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
