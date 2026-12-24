
using NexorHire.Models.Candidate;

namespace NexorHire.Repositories.Interfaces
{
    public interface IApplicationRepository
    {
        Task<List<JobApplication>> GetByCandidateIdAsync(int candidateId, CancellationToken cancellationToken = default);
        Task<JobApplication?> GetByIdAsync(int applicationId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int candidateId, int jobId, CancellationToken cancellationToken = default);
        Task<JobApplication> ApplyAsync(JobApplication application, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(int applicationId, string status, CancellationToken cancellationToken = default);
    }
}
