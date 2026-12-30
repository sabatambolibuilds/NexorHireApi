using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.JobSearch;
using NexorHire.Interfaces;

namespace NexorHire.Services;

public sealed class JobSearchService(ApplicationDbContext dbContext) : IJobSearchService
{
    public async Task<PagedJobSearchResultDTO> SearchAsync(JobFilterDTO filter, CancellationToken cancellationToken = default)
    {
        if (filter.Page < 1 || filter.PageSize is < 1 or > 100) throw new ArgumentException("Invalid pagination parameters.");

        var sortBy = filter.SortBy?.Trim().ToLowerInvariant() ?? "recent";
        if (sortBy is not ("recent" or "title")) throw new ArgumentException("SortBy must be recent or title.");

        var query = dbContext.JobSearchListings.AsNoTracking().Where(x => x.Status == "Open");
        if (!string.IsNullOrWhiteSpace(filter.Keyword)) query = query.Where(x => x.Title.Contains(filter.Keyword) || x.Description.Contains(filter.Keyword));
        if (!string.IsNullOrWhiteSpace(filter.Location)) query = query.Where(x => x.Location.Contains(filter.Location));
        if (!string.IsNullOrWhiteSpace(filter.Skills)) query = query.Where(x => x.Skills.Contains(filter.Skills));
        if (!string.IsNullOrWhiteSpace(filter.JobType)) query = query.Where(x => x.JobType == filter.JobType);
        if (!string.IsNullOrWhiteSpace(filter.Experience)) query = query.Where(x => x.Experience == filter.Experience);
        var total = await query.CountAsync(cancellationToken);
        query = sortBy == "title" ? query.OrderBy(x => x.Title) : query.OrderByDescending(x => x.PostedAtUtc);
        var items = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).Select(x => new JobSearchResultDTO(x.JobSearchListingId, x.Title, x.Description, x.Location, x.Skills, x.JobType, x.Experience, x.PostedAtUtc)).ToListAsync(cancellationToken);
        return new(items, filter.Page, filter.PageSize, total);
    }

    public async Task<JobSearchResultDTO?> GetAsync(int jobId, CancellationToken cancellationToken = default) =>
        await dbContext.JobSearchListings.AsNoTracking().Where(x => x.JobSearchListingId == jobId && x.Status == "Open").Select(x => new JobSearchResultDTO(x.JobSearchListingId, x.Title, x.Description, x.Location, x.Skills, x.JobType, x.Experience, x.PostedAtUtc)).SingleOrDefaultAsync(cancellationToken);
}