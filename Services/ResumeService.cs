using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using NexorHire.DTOs.Candidate;
using NexorHire.Interfaces;
using NexorHire.Models.Candidate;
using NexorHire.Repositories.Interfaces;
using NexorHire.Validators;

namespace NexorHire.Services
{
    public class ResumeService : IResumeService
    {
        private readonly ICandidateRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public ResumeService(ICandidateRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        public async Task<ResumeDTO> UploadAsync(string userId, IFormFile file, CancellationToken cancellationToken = default)
        {
            await CandidateValidator.ValidateResumeContentAsync(file, cancellationToken);
            var candidate = await _repository.GetByUserIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Candidate profile was not found.");
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var directory = Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes", candidate.CandidateId.ToString());
            Directory.CreateDirectory(directory);
            var storedName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(directory, storedName);
            var persisted = false;
            try
            {
                await using (var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous))
                    await file.CopyToAsync(stream, cancellationToken);
                var resume = await _repository.AddResumeAsync(userId, new Resume
                {
                    FileName = Path.GetFileName(file.FileName),
                    FilePath = Path.GetRelativePath(_environment.ContentRootPath, fullPath),
                    ContentType = CandidateValidator.GetResumeContentType(extension),
                    FileSize = file.Length,
                    IsDefault = true
                }, cancellationToken);
                if (resume is null) throw new KeyNotFoundException("Candidate profile was not found.");
                persisted = true;
                return ToDto(resume);
            }
            finally
            {
                if (!persisted && File.Exists(fullPath)) File.Delete(fullPath);
            }
        }

        public async Task<IReadOnlyList<ResumeDTO>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
            (await _repository.GetResumesAsync(userId, cancellationToken)).Select(ToDto).ToArray();

        public async Task<(string Path, string ContentType, string FileName)?> GetFileAsync(string userId, int resumeId, CancellationToken cancellationToken = default)
        {
            var resume = await _repository.GetResumeAsync(userId, resumeId, cancellationToken);
            if (resume is null) return null;
            var fullPath = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, resume.FilePath));
            var root = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes")) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Stored resume path is invalid.");
            return (fullPath, resume.ContentType ?? "application/octet-stream", resume.FileName);
        }

        public async Task<bool> DeleteAsync(string userId, int resumeId, CancellationToken cancellationToken = default)
        {
            var resume = await _repository.GetResumeAsync(userId, resumeId, cancellationToken);
            if (resume is null) return false;
            var fullPath = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, resume.FilePath));
            var root = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes")) + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Stored resume path is invalid.");
            var deleted = await _repository.RemoveResumeAsync(userId, resumeId, cancellationToken);
            if (deleted && File.Exists(fullPath)) File.Delete(fullPath);
            return deleted;
        }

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
