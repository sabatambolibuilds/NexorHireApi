using NexorHire.DTOs.Candidate;
using NexorHire.Interfaces;
using NexorHire.Models.Candidate;
using NexorHire.Repositories.Interfaces;
using NexorHire.Validators;

namespace NexorHire.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _repository;

        public CandidateService(ICandidateRepository repository) => _repository = repository;

        public async Task<CandidateDTO?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            var candidate = await _repository.GetByUserIdAsync(userId, cancellationToken);
            return candidate is null ? null : ToDto(candidate);
        }

        public async Task<CandidateDTO> UpsertAsync(string userId, UpdateCandidateDTO update, CancellationToken cancellationToken = default)
        {
            CandidateValidator.ValidateProfile(update);
            var candidate = await _repository.GetByUserIdAsync(userId, cancellationToken) ?? new Candidate { UserId = userId };
            candidate.FirstName = update.FirstName.Trim();
            candidate.LastName = update.LastName.Trim();
            candidate.Gender = update.Gender;
            candidate.DateOfBirth = update.DateOfBirth;
            candidate.PhoneNumber = update.PhoneNumber;
            candidate.Address = update.Address;
            candidate.City = update.City;
            candidate.Education = update.Education;
            candidate.University = update.University;
            candidate.GraduationYear = update.GraduationYear;
            candidate.ExperienceYears = update.ExperienceYears;
            candidate.CurrentJobTitle = update.CurrentJobTitle;
            candidate.PreferredJobLocation = update.PreferredJobLocation;
            candidate.UpdatedAt = DateTime.UtcNow;
            candidate = candidate.CandidateId == 0
                ? await _repository.CreateAsync(candidate, cancellationToken)
                : await _repository.UpdateAsync(candidate, cancellationToken);
            return ToDto(candidate);
        }

        public async Task<CandidateSkill> AddSkillAsync(string userId, string skillName, string? proficiencyLevel, CancellationToken cancellationToken = default)
        {
            CandidateValidator.ValidateSkill(skillName, proficiencyLevel);
            return await _repository.AddSkillAsync(userId, skillName.Trim(), proficiencyLevel, cancellationToken)
                ?? throw new KeyNotFoundException("Candidate profile was not found.");
        }

        public Task<bool> RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default) =>
            _repository.RemoveSkillAsync(userId, skillId, cancellationToken);

        public async Task<IReadOnlyList<SavedJob>> GetSavedJobsAsync(string userId, CancellationToken cancellationToken = default) =>
            await _repository.GetSavedJobsAsync(userId, cancellationToken);

        public async Task<bool> SaveJobAsync(string userId, int jobId, CancellationToken cancellationToken = default)
        {
            if (jobId <= 0) throw new ArgumentOutOfRangeException(nameof(jobId), "Job ID must be positive.");
            return await _repository.SaveJobAsync(userId, jobId, cancellationToken);
        }

        public Task<bool> RemoveSavedJobAsync(string userId, int jobId, CancellationToken cancellationToken = default) =>
            _repository.RemoveSavedJobAsync(userId, jobId, cancellationToken);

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
            Skills = candidate.Skills.Select(skill => skill.SkillName).ToList()
        };
    }
}
