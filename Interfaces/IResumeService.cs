using Microsoft.AspNetCore.Http;
using NexorHire.DTOs.Candidate;

namespace NexorHire.Interfaces
{
    public interface IResumeService
    {
        Task<ResumeDTO> UploadAsync(string userId, IFormFile file, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ResumeDTO>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<(string Path, string ContentType, string FileName)?> GetFileAsync(string userId, int resumeId, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(string userId, int resumeId, CancellationToken cancellationToken = default);
    }
}
