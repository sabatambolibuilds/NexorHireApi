using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Interview;
using NexorHire.Interfaces;
using NexorHire.Models.Recruitment;

namespace NexorHire.Services;

public sealed class InterviewService(ApplicationDbContext dbContext) : IInterviewService
{
    private static readonly string[] AllowedStatuses = ["Scheduled", "Completed", "Cancelled"];

    public async Task<InterviewResponseDTO> ScheduleAsync(int employerUserId, ScheduleInterviewDTO request, CancellationToken cancellationToken = default)
    {
        if (request is null || request.CandidateUserId <= 0) throw new ArgumentException("A valid candidate is required.");
        if (request.ScheduledAtUtc <= DateTime.UtcNow) throw new ArgumentException("Interview time must be in the future.");
        var candidateExists = await dbContext.ApplicationUsers.AnyAsync(x => x.UserId == request.CandidateUserId && x.Role == "Candidate", cancellationToken);
        if (!candidateExists) throw new ArgumentException("Candidate was not found.");

        var interview = new Interview
        {
            CandidateUserId = request.CandidateUserId,
            EmployerUserId = employerUserId,
            Title = request.Title.Trim(),
            ScheduledAtUtc = request.ScheduledAtUtc,
            MeetingLink = request.MeetingLink.Trim(),
            Notes = request.Notes?.Trim() ?? string.Empty
        };
        dbContext.Interviews.Add(interview);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Map(interview);
    }

    public async Task<InterviewResponseDTO?> GetAsync(int userId, int interviewId, CancellationToken cancellationToken = default)
    {
        var interview = await dbContext.Interviews.AsNoTracking().SingleOrDefaultAsync(x => x.InterviewId == interviewId && (x.CandidateUserId == userId || x.EmployerUserId == userId), cancellationToken);
        return interview is null ? null : Map(interview);
    }

    public async Task<IReadOnlyList<InterviewResponseDTO>> GetCandidateInterviewsAsync(int candidateUserId, CancellationToken cancellationToken = default) =>
        await dbContext.Interviews.AsNoTracking().Where(x => x.CandidateUserId == candidateUserId).OrderBy(x => x.ScheduledAtUtc).Select(x => new InterviewResponseDTO(x.InterviewId, x.CandidateUserId, x.EmployerUserId, x.Title, x.ScheduledAtUtc, x.MeetingLink, x.Notes, x.Status, x.CreatedAtUtc, x.UpdatedAtUtc)).ToListAsync(cancellationToken);

    public async Task<InterviewResponseDTO?> UpdateAsync(int userId, int interviewId, UpdateInterviewDTO request, CancellationToken cancellationToken = default)
    {
        if (request is null || request.ScheduledAtUtc <= DateTime.UtcNow) throw new ArgumentException("Valid future interview details are required.");
        var interview = await dbContext.Interviews.SingleOrDefaultAsync(x => x.InterviewId == interviewId && x.EmployerUserId == userId, cancellationToken);
        if (interview is null) return null;
        if (interview.Status == "Cancelled") throw new ArgumentException("Cancelled interviews cannot be updated.");
        interview.Title = request.Title.Trim(); interview.ScheduledAtUtc = request.ScheduledAtUtc; interview.MeetingLink = request.MeetingLink.Trim(); interview.Notes = request.Notes?.Trim() ?? string.Empty; interview.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Map(interview);
    }

    public async Task<bool> UpdateStatusAsync(int userId, int interviewId, UpdateInterviewStatusDTO request, CancellationToken cancellationToken = default)
    {
        var status = request.Status.Trim();
        if (!AllowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase)) throw new ArgumentException("Interview status is invalid.");
        var interview = await dbContext.Interviews.SingleOrDefaultAsync(x => x.InterviewId == interviewId && (x.EmployerUserId == userId || x.CandidateUserId == userId), cancellationToken);
        if (interview is null) return false;
        interview.Status = status; interview.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken); return true;
    }

    public async Task<bool> CancelAsync(int userId, int interviewId, CancellationToken cancellationToken = default)
    {
        var interview = await dbContext.Interviews.SingleOrDefaultAsync(x => x.InterviewId == interviewId && (x.EmployerUserId == userId || x.CandidateUserId == userId), cancellationToken);
        if (interview is null) return false;
        interview.Status = "Cancelled"; interview.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken); return true;
    }

    private static InterviewResponseDTO Map(Interview x) => new(x.InterviewId, x.CandidateUserId, x.EmployerUserId, x.Title, x.ScheduledAtUtc, x.MeetingLink, x.Notes, x.Status, x.CreatedAtUtc, x.UpdatedAtUtc);
}
