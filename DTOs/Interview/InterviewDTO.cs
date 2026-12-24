using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.Interview;

public sealed class ScheduleInterviewDTO
{
    [Range(1, int.MaxValue)] public int CandidateUserId { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [Required] public DateTime ScheduledAtUtc { get; set; }
    [Required, StringLength(500)] public string MeetingLink { get; set; } = string.Empty;
    [StringLength(1000)] public string Notes { get; set; } = string.Empty;
}

public sealed class UpdateInterviewDTO
{
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [Required] public DateTime ScheduledAtUtc { get; set; }
    [Required, StringLength(500)] public string MeetingLink { get; set; } = string.Empty;
    [StringLength(1000)] public string Notes { get; set; } = string.Empty;
}

public sealed class UpdateInterviewStatusDTO
{
    [Required, StringLength(30)] public string Status { get; set; } = string.Empty;
}

public sealed record InterviewResponseDTO(
    int InterviewId, int CandidateUserId, int EmployerUserId, string Title,
    DateTime ScheduledAtUtc, string MeetingLink, string Notes, string Status,
    DateTime CreatedAtUtc, DateTime UpdatedAtUtc);
