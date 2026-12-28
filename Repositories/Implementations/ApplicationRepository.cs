using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.Models.Candidate;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Repositories.Implementations
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationRepository(ApplicationDbContext context) => _context = context;

        public Task<List<JobApplication>> GetByCandidateIdAsync(int candidateId, CancellationToken cancellationToken = default) =>
            _context.JobApplications.AsNoTracking().Where(item => item.CandidateId == candidateId)
                .OrderByDescending(item => item.AppliedAt).ToListAsync(cancellationToken);

        public Task<JobApplication?> GetByIdAsync(int applicationId, CancellationToken cancellationToken = default) =>
            _context.JobApplications.AsNoTracking().FirstOrDefaultAsync(item => item.JobApplicationId == applicationId, cancellationToken);

        public Task<bool> ExistsAsync(int candidateId, int jobId, CancellationToken cancellationToken = default) =>
            _context.JobApplications.AnyAsync(item => item.CandidateId == candidateId && item.JobId == jobId, cancellationToken);

        public async Task<JobApplication> ApplyAsync(JobApplication application, CancellationToken cancellationToken = default)
        {
            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync(cancellationToken);
            return application;
        }

        public async Task<bool> UpdateStatusAsync(int applicationId, string status, CancellationToken cancellationToken = default)
        {
            var application = await _context.JobApplications.FirstOrDefaultAsync(item => item.JobApplicationId == applicationId, cancellationToken);
            if (application is null) return false;
            application.Status = status;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
