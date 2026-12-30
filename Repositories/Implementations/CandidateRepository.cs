using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.Models.Candidate;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Repositories.Implementations
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly ApplicationDbContext _context;

        public CandidateRepository(ApplicationDbContext context) => _context = context;

        public Task<Candidate?> GetByIdAsync(int candidateId, CancellationToken cancellationToken = default) =>
            _context.Candidates.Include(candidate => candidate.Skills).FirstOrDefaultAsync(candidate => candidate.CandidateId == candidateId, cancellationToken);

        public Task<Candidate?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default) =>
            _context.Candidates.Include(candidate => candidate.Skills).FirstOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);

        public async Task<Candidate> CreateAsync(Candidate candidate, CancellationToken cancellationToken = default)
        {
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync(cancellationToken);
            return candidate;
        }

        public async Task<Candidate> UpdateAsync(Candidate candidate, CancellationToken cancellationToken = default)
        {
            _context.Candidates.Update(candidate);
            await _context.SaveChangesAsync(cancellationToken);
            return candidate;
        }

        public async Task<bool> DeleteAsync(int candidateId, CancellationToken cancellationToken = default)
        {
            var candidate = await _context.Candidates.FindAsync(new object[] { candidateId }, cancellationToken);
            if (candidate is null) return false;
            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<CandidateSkill?> AddSkillAsync(
            string userId,
            string skillName,
            string? proficiencyLevel,
            CancellationToken cancellationToken = default)
        {
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);

            if (candidate is null) return null;

            var skill = new CandidateSkill
            {
                CandidateId = candidate.CandidateId,
                SkillName = skillName,
                ProficiencyLevel = int.TryParse(proficiencyLevel, out var level) ? level : null
            };

            _context.CandidateSkills.Add(skill);
            await _context.SaveChangesAsync(cancellationToken);

            return skill;
        }
        public async Task<bool> RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default)
        {
            var skill = await _context.CandidateSkills.Include(item => item.Candidate)
                .FirstOrDefaultAsync(item => item.CandidateSkillId == skillId && item.Candidate!.UserId == userId, cancellationToken);
            if (skill is null) return false;
            _context.CandidateSkills.Remove(skill);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<SavedJob>> GetSavedJobsAsync(string userId, CancellationToken cancellationToken = default) =>
            await _context.SavedJobs.Where(item => item.Candidate!.UserId == userId).OrderByDescending(item => item.SavedAt).ToListAsync(cancellationToken);

        public async Task<bool> SaveJobAsync(string userId, int jobId, CancellationToken cancellationToken = default)
        {
            var candidate = await _context.Candidates.FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);
            if (candidate is null) return false;
            if (await _context.SavedJobs.AnyAsync(item => item.CandidateId == candidate.CandidateId && item.JobId == jobId, cancellationToken)) return false;
            _context.SavedJobs.Add(new SavedJob { CandidateId = candidate.CandidateId, JobId = jobId });
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> RemoveSavedJobAsync(string userId, int jobId, CancellationToken cancellationToken = default)
        {
            var savedJob = await _context.SavedJobs.FirstOrDefaultAsync(item => item.JobId == jobId && item.Candidate!.UserId == userId, cancellationToken);
            if (savedJob is null) return false;
            _context.SavedJobs.Remove(savedJob);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<Resume>> GetResumesAsync(string userId, CancellationToken cancellationToken = default) =>
            await _context.Resumes.Where(item => item.Candidate!.UserId == userId).OrderByDescending(item => item.UploadedAt).ToListAsync(cancellationToken);

        public Task<Resume?> GetResumeAsync(string userId, int resumeId, CancellationToken cancellationToken = default) =>
            _context.Resumes.FirstOrDefaultAsync(item => item.ResumeId == resumeId && item.Candidate!.UserId == userId, cancellationToken);

        public async Task<Resume?> AddResumeAsync(string userId, Resume resume, CancellationToken cancellationToken = default)
        {
            var candidate = await _context.Candidates.FirstOrDefaultAsync(item => item.UserId == userId, cancellationToken);
            if (candidate is null) return null;
            resume.CandidateId = candidate.CandidateId;
            if (resume.IsDefault)
            {
                var existing = await _context.Resumes.Where(item => item.CandidateId == candidate.CandidateId && item.IsDefault).ToListAsync(cancellationToken);
                foreach (var item in existing) item.IsDefault = false;
            }
            _context.Resumes.Add(resume);
            await _context.SaveChangesAsync(cancellationToken);
            return resume;
        }

        public async Task<bool> RemoveResumeAsync(string userId, int resumeId, CancellationToken cancellationToken = default)
        {
            var resume = await GetResumeAsync(userId, resumeId, cancellationToken);
            if (resume is null) return false;
            _context.Resumes.Remove(resume);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
