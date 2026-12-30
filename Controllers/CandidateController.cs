
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Candidate;
using NexorHire.Models.Candidate;
using NexorHire.Validators;

namespace NexorHire.Controllers
{
    [Route("api/candidates")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CandidateController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            var candidate = await _context.Candidates
                .AsNoTracking()
                .Include(item => item.Skills)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            return candidate is null
                ? NotFound("Candidate profile was not found.")
                : Ok(ToDto(candidate));
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe(
            [FromBody] UpdateCandidateDTO dto,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            try
            {
                CandidateValidator.ValidateProfile(dto);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { error = exception.Message });
            }

            var candidate = await _context.Candidates
                .Include(item => item.Skills)
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (candidate is null)
            {
                candidate = new Candidate { UserId = userId };
                _context.Candidates.Add(candidate);
            }

            candidate.FirstName = dto.FirstName.Trim();
            candidate.LastName = dto.LastName.Trim();
            candidate.Gender = dto.Gender;
            candidate.DateOfBirth = dto.DateOfBirth;
            candidate.PhoneNumber = dto.PhoneNumber;
            candidate.Address = dto.Address;
            candidate.City = dto.City;
            candidate.Education = dto.Education;
            candidate.University = dto.University;
            candidate.GraduationYear = dto.GraduationYear;
            candidate.ExperienceYears = dto.ExperienceYears;
            candidate.CurrentJobTitle = dto.CurrentJobTitle;
            candidate.PreferredJobLocation = dto.PreferredJobLocation;
            candidate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ToDto(candidate));
        }

        [HttpPost("me/skills")]
        public async Task<IActionResult> AddSkill(
            [FromBody] SkillInputDTO request,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            try
            {
                CandidateValidator.ValidateSkill(
                    request.SkillName,
                    request.ProficiencyLevel);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { error = exception.Message });
            }

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (candidate is null)
                return NotFound("Candidate profile was not found.");

            var skill = new CandidateSkill
            {
                CandidateId = candidate.CandidateId,
                SkillName = request.SkillName.Trim(),
                ProficiencyLevel = int.TryParse(request.ProficiencyLevel, out var level) ? level : null
            };

            _context.CandidateSkills.Add(skill);

            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(
                nameof(GetMe),
                new { },
                new
                {
                    skill.CandidateSkillId,
                    skill.SkillName,
                    skill.ProficiencyLevel
                });
        }

        [HttpDelete("me/skills/{skillId:int}")]
        public async Task<IActionResult> RemoveSkill(
            int skillId,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            var skill = await _context.CandidateSkills
                .Include(item => item.Candidate)
                .FirstOrDefaultAsync(
                    item => item.CandidateSkillId == skillId &&
                            item.Candidate!.UserId == userId,
                    cancellationToken);

            if (skill is null)
                return NotFound();

            _context.CandidateSkills.Remove(skill);

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpGet("me/saved-jobs")]
        public async Task<IActionResult> GetSavedJobs(
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            var savedJobs = await _context.SavedJobs
                .AsNoTracking()
                .Where(item => item.Candidate!.UserId == userId)
                .OrderByDescending(item => item.SavedAt)
                .Select(item => new
                {
                    item.SavedJobId,
                    item.JobId,
                    item.SavedAt
                })
                .ToListAsync(cancellationToken);

            return Ok(savedJobs);
        }

        [HttpPost("me/saved-jobs/{jobId:int}")]
        public async Task<IActionResult> SaveJob(
            int jobId,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            if (jobId <= 0)
                return BadRequest("Job ID must be positive.");

            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(
                    item => item.UserId == userId,
                    cancellationToken);

            if (candidate is null)
                return NotFound("Candidate profile was not found.");

            if (await _context.SavedJobs.AnyAsync(
                item => item.CandidateId == candidate.CandidateId &&
                        item.JobId == jobId,
                cancellationToken))
            {
                return Conflict("This job is already saved.");
            }

            _context.SavedJobs.Add(new SavedJob
            {
                CandidateId = candidate.CandidateId,
                JobId = jobId
            });

            await _context.SaveChangesAsync(cancellationToken);

            return Ok();
        }

        [HttpDelete("me/saved-jobs/{jobId:int}")]
        public async Task<IActionResult> RemoveSavedJob(
            int jobId,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();

            if (userId is null)
                return Unauthorized();

            var savedJob = await _context.SavedJobs
                .FirstOrDefaultAsync(
                    item => item.JobId == jobId &&
                            item.Candidate!.UserId == userId,
                    cancellationToken);

            if (savedJob is null)
                return NotFound();

            _context.SavedJobs.Remove(savedJob);

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue("sub");
        }

        public sealed class SkillInputDTO
        {
            public string SkillName { get; set; } = string.Empty;

            public string? ProficiencyLevel { get; set; }
        }

        private static CandidateDTO ToDto(Candidate candidate) => new()
        {
            CandidateId = candidate.CandidateId,
            FirstName = candidate.FirstName,
            LastName = candidate.LastName,
            Gender = candidate.Gender,
            DateOfBirth = candidate.DateOfBirth,
            PhoneNumber = candidate.PhoneNumber,
            Address = candidate.Address,
            City = candidate.City,
            Education = candidate.Education,
            University = candidate.University,
            GraduationYear = candidate.GraduationYear,
            ExperienceYears = candidate.ExperienceYears,
            CurrentJobTitle = candidate.CurrentJobTitle,
            PreferredJobLocation = candidate.PreferredJobLocation,
            Skills = candidate.Skills
                .Select(skill => skill.SkillName)
                .ToList()
        };
    }
}
