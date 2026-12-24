using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Candidate;
using NexorHire.Models.Candidate;
using NexorHire.Validators;

namespace NexorHire.Controllers
{
    [Route("api/candidates/me/resume")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private const long MaximumResumeSize = 5 * 1024 * 1024;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ResumeController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaximumResumeSize)]
        public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            try { await CandidateValidator.ValidateResumeContentAsync(file, cancellationToken); }
            catch (ArgumentException exception) { return BadRequest(new { error = exception.Message }); }
            var candidate = await _context.Candidates.FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);
            if (candidate is null) return NotFound("Candidate profile was not found.");
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var directory = Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes", candidate.CandidateId.ToString());
            Directory.CreateDirectory(directory);
            var fullPath = Path.Combine(directory, $"{Guid.NewGuid():N}{extension}");
            await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
                await file.CopyToAsync(stream, cancellationToken);
            var resume = new Resume
            {
                CandidateId = candidate.CandidateId,
                FileName = Path.GetFileName(file.FileName),
                FilePath = Path.GetRelativePath(_environment.ContentRootPath, fullPath),
                ContentType = CandidateValidator.GetResumeContentType(extension),
                FileSize = file.Length,
                IsDefault = true
            };
            var existing = await _context.Resumes.Where(item => item.CandidateId == candidate.CandidateId && item.IsDefault).ToListAsync(cancellationToken);
            foreach (var prior in existing) prior.IsDefault = false;
            _context.Resumes.Add(resume);
            var saved = false;
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                saved = true;
            }
            finally
            {
                if (!saved && System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
            }
            return Ok(ToDto(resume));
        }

        [HttpGet]
        public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            var resumes = await _context.Resumes.AsNoTracking().Where(item => item.Candidate!.UserId == userId)
                .OrderByDescending(item => item.UploadedAt).ToListAsync(cancellationToken);
            return Ok(resumes.Select(ToDto));
        }

        [HttpDelete("{resumeId:int}")]
        public async Task<IActionResult> Delete(int resumeId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId is null) return Unauthorized();
            var resume = await _context.Resumes.Include(item => item.Candidate)
                .FirstOrDefaultAsync(item => item.ResumeId == resumeId && item.Candidate!.UserId == userId, cancellationToken);
            if (resume is null) return NotFound();
            var fullPath = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, resume.FilePath));
            var root = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes")) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return Problem("Stored resume path is invalid.");
            _context.Resumes.Remove(resume);
            await _context.SaveChangesAsync(cancellationToken);
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
            return NoContent();
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

        private static ResumeDTO ToDto(Resume resume) => new()
        {
            ResumeId = resume.ResumeId,
            CandidateId = resume.CandidateId,
            FileName = resume.FileName,
            ContentType = resume.ContentType,
            FileSize = resume.FileSize,
            IsDefault = resume.IsDefault,
            UploadedAt = resume.UploadedAt
        };
    }
}
