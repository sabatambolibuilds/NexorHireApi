namespace NexorHire.DTOs.JobSearch;

public sealed record JobSearchResultDTO(
    int JobId, string Title, string Description, string Location,
    string Skills, string JobType, string Experience, DateTime PostedAtUtc);

public sealed record PagedJobSearchResultDTO(
    IReadOnlyList<JobSearchResultDTO> Items, int Page, int PageSize, int TotalCount);
