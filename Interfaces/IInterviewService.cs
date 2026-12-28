using NexorHire.DTOs.Interview;

namespace NexorHire.Interfaces;

public interface IInterviewService
{
    Task<InterviewResponseDTO> ScheduleAsync(int employerUserId, ScheduleInterviewDTO request, CancellationToken cancellationToken = default);
    Task<InterviewResponseDTO?> GetAsync(int userId, int interviewId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InterviewResponseDTO>> GetCandidateInterviewsAsync(int candidateUserId, CancellationToken cancellationToken = default);
    Task<InterviewResponseDTO?> UpdateAsync(int userId, int interviewId, UpdateInterviewDTO request, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int userId, int interviewId, UpdateInterviewStatusDTO request, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(int userId, int interviewId, CancellationToken cancellationToken = default);
}
