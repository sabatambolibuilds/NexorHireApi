using NexorHire.DTOs.Application;
using NexorHire.DTOs.Candidate;

namespace NexorHire.Interfaces
{
    public interface ICandidateApplicationService
    {
        Task<CandidateApplicationDTO> ApplyAsync(string userId, int jobId, string? coverLetter, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ApplicationHistoryDTO>> GetHistoryAsync(string userId, CancellationToken cancellationToken = default);
        Task<ApplicationStatusDTO?> GetStatusAsync(string userId, int applicationId, CancellationToken cancellationToken = default);
    }
}
