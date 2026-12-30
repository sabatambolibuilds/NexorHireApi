using NexorHire.DTOs.Candidate;
using NexorHire.Models.Candidate;

namespace NexorHire.Interfaces
{
    public interface ICandidateService
    {
        Task<CandidateDTO?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<CandidateDTO> UpsertAsync(string userId, UpdateCandidateDTO update, CancellationToken cancellationToken = default);
        Task<CandidateSkill> AddSkillAsync(string userId, string skillName, string? proficiencyLevel, CancellationToken cancellationToken = default);
        Task<bool> RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<SavedJob>> GetSavedJobsAsync(string userId, CancellationToken cancellationToken = default);
        Task<bool> SaveJobAsync(string userId, int jobId, CancellationToken cancellationToken = default);
        Task<bool> RemoveSavedJobAsync(string userId, int jobId, CancellationToken cancellationToken = default);
    }
}
