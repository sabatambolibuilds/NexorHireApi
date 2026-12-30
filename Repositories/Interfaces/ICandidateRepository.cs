
using NexorHire.Models.Candidate;

namespace NexorHire.Repositories.Interfaces
{
    public interface ICandidateRepository
    {
        Task<Candidate?> GetByIdAsync(int candidateId, CancellationToken cancellationToken = default);
        Task<Candidate?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<Candidate> CreateAsync(Candidate candidate, CancellationToken cancellationToken = default);
        Task<Candidate> UpdateAsync(Candidate candidate, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int candidateId, CancellationToken cancellationToken = default);
        Task<CandidateSkill?> AddSkillAsync(string userId, string skillName, string? proficiencyLevel, CancellationToken cancellationToken = default);
        Task<bool> RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default);
        Task<List<SavedJob>> GetSavedJobsAsync(string userId, CancellationToken cancellationToken = default);
        Task<bool> SaveJobAsync(string userId, int jobId, CancellationToken cancellationToken = default);
        Task<bool> RemoveSavedJobAsync(string userId, int jobId, CancellationToken cancellationToken = default);
        Task<List<Resume>> GetResumesAsync(string userId, CancellationToken cancellationToken = default);
        Task<Resume?> GetResumeAsync(string userId, int resumeId, CancellationToken cancellationToken = default);
        Task<Resume?> AddResumeAsync(string userId, Resume resume, CancellationToken cancellationToken = default);
        Task<bool> RemoveResumeAsync(string userId, int resumeId, CancellationToken cancellationToken = default);
    }
}
