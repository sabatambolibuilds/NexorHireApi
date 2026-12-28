using NexorHire.DTOs.Application;
using NexorHire.DTOs.Candidate;
using NexorHire.Interfaces;
using NexorHire.Models.Candidate;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Services
{
    public class CandidateApplicationService : ICandidateApplicationService
    {
        private readonly ICandidateRepository _candidates;
        private readonly IApplicationRepository _applications;

        public CandidateApplicationService(ICandidateRepository candidates, IApplicationRepository applications)
        {
            _candidates = candidates;
            _applications = applications;
        }

        public async Task<CandidateApplicationDTO> ApplyAsync(string userId, int jobId, string? coverLetter, CancellationToken cancellationToken = default)
        {
            if (jobId <= 0) throw new ArgumentOutOfRangeException(nameof(jobId), "Job ID must be positive.");
            if (coverLetter?.Length > 2000) throw new ArgumentException("Cover letter cannot exceed 2000 characters.", nameof(coverLetter));
            var candidate = await _candidates.GetByUserIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Candidate profile was not found.");
            if (await _applications.ExistsAsync(candidate.CandidateId, jobId, cancellationToken))
                throw new InvalidOperationException("You have already applied for this job.");
            var application = await _applications.ApplyAsync(new JobApplication
            {
                CandidateId = candidate.CandidateId,
                JobId = jobId,
                CoverLetter = coverLetter?.Trim()
            }, cancellationToken);
            return new CandidateApplicationDTO
            {
                JobApplicationId = application.JobApplicationId,
                CandidateId = application.CandidateId,
                JobId = application.JobId,
                Status = application.Status,
                CoverLetter = application.CoverLetter,
                AppliedAt = application.AppliedAt
            };
        }

        public async Task<IReadOnlyList<ApplicationHistoryDTO>> GetHistoryAsync(string userId, CancellationToken cancellationToken = default)
        {
            var candidate = await _candidates.GetByUserIdAsync(userId, cancellationToken);
            if (candidate is null) return Array.Empty<ApplicationHistoryDTO>();
            var applications = await _applications.GetByCandidateIdAsync(candidate.CandidateId, cancellationToken);
            return applications.Select(application => new ApplicationHistoryDTO
            {
                JobApplicationId = application.JobApplicationId,
                JobId = application.JobId,
                Status = application.Status,
                CoverLetter = application.CoverLetter,
                AppliedAt = application.AppliedAt
            }).ToArray();
        }

        public async Task<ApplicationStatusDTO?> GetStatusAsync(string userId, int applicationId, CancellationToken cancellationToken = default)
        {
            var candidate = await _candidates.GetByUserIdAsync(userId, cancellationToken);
            if (candidate is null) return null;
            var application = await _applications.GetByIdAsync(applicationId, cancellationToken);
            if (application is null || application.CandidateId != candidate.CandidateId) return null;
            return new ApplicationStatusDTO
            {
                JobApplicationId = application.JobApplicationId,
                JobId = application.JobId,
                Status = application.Status,
                AppliedAt = application.AppliedAt
            };
        }
    }
}
