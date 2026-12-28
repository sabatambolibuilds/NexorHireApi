using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Application;
using NexorHire.DTOs.Candidate;
using NexorHire.Models.Candidate;

namespace NexorHire.Controllers
{
    [ApiController]
    public class CandidateApplicationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CandidateApplicationController(ApplicationDbContext context) => _context = context;

        [HttpPost("api/jobs/{jobId:int}/apply")]
        public async Task<IActionResult> Apply(int jobId, [FromBody] CandidateApplicationDTO request, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            if (jobId <= 0) return BadRequest("Job ID must be positive.");
            if (request.CoverLetter?.Length > 2000) return BadRequest("Cover letter cannot exceed 2000 characters.");
            var candidate = await _context.Candidates.FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);
            if (candidate is null) return NotFound("Candidate profile was not found.");
            if (await _context.JobApplications.AnyAsync(item => item.CandidateId == candidate.CandidateId && item.JobId == jobId, cancellationToken))
                return Conflict("You have already applied for this job.");
            var application = new JobApplication { CandidateId = candidate.CandidateId, JobId = jobId, CoverLetter = request.CoverLetter?.Trim() };
            _context.JobApplications.Add(application);
            try { await _context.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException)
            {
                if (await _context.JobApplications.AnyAsync(item => item.CandidateId == candidate.CandidateId && item.JobId == jobId, cancellationToken))
                    return Conflict("You have already applied for this job.");
                throw;
            }
            var response = ToDto(application);
            return CreatedAtAction(nameof(GetApplication), new { applicationId = application.JobApplicationId }, response);
        }

        [HttpGet("api/candidates/me/applications")]
        public async Task<IActionResult> GetApplications(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            var applications = await _context.JobApplications.AsNoTracking()
                .Where(item => item.Candidate!.UserId == userId).OrderByDescending(item => item.AppliedAt)
                .Select(item => new ApplicationHistoryDTO
                {
                    JobApplicationId = item.JobApplicationId,
                    JobId = item.JobId,
                    Status = item.Status,
                    CoverLetter = item.CoverLetter,
                    AppliedAt = item.AppliedAt
                }).ToListAsync(cancellationToken);
            return Ok(applications);
        }

        [HttpGet("api/candidates/me/applications/{applicationId:int}")]
        public async Task<IActionResult> GetApplication(int applicationId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            var application = await _context.JobApplications.AsNoTracking()
                .Where(item => item.JobApplicationId == applicationId && item.Candidate!.UserId == userId)
                .Select(item => new ApplicationStatusDTO
                {
                    JobApplicationId = item.JobApplicationId,
                    JobId = item.JobId,
                    Status = item.Status,
                    AppliedAt = item.AppliedAt
                }).FirstOrDefaultAsync(cancellationToken);
            return application is null ? NotFound() : Ok(application);
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

        private static CandidateApplicationDTO ToDto(JobApplication application) => new()
        {
            JobApplicationId = application.JobApplicationId,
            CandidateId = application.CandidateId,
            JobId = application.JobId,
            Status = application.Status,
            CoverLetter = application.CoverLetter,
            AppliedAt = application.AppliedAt
        };
    }
}
