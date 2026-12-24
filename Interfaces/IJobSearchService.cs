using NexorHire.DTOs.JobSearch;

namespace NexorHire.Interfaces;

public interface IJobSearchService
{
    Task<PagedJobSearchResultDTO> SearchAsync(JobFilterDTO filter, CancellationToken cancellationToken = default);
    Task<JobSearchResultDTO?> GetAsync(int jobId, CancellationToken cancellationToken = default);
}
