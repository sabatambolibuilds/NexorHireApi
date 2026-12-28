
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;
using NexorHire.Models.Employer;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IEmployerRepository _employerRepository;

        public JobService(
            IJobRepository jobRepository,
            IEmployerRepository employerRepository)
        {
            _jobRepository = jobRepository;
            _employerRepository = employerRepository;
        }

        private static JobDTO ToDTO(Job job)
        {
            return new JobDTO
            {
                JobId = job.JobId,
                JobTitle = job.JobTitle,
                JobDescription = job.JobDescription,
                Department = job.Department,
                Location = job.Location,
                EmploymentType = job.EmploymentType,
                Salary = job.Salary,
                EmployerId = job.EmployerId,
                CreatedAt = job.CreatedAt,
                UpdatedAt = job.UpdatedAt,
                IsActive = job.IsActive
            };
        }

        public async Task<List<JobDTO>> GetAllAsync()
        {
            var jobs = await _jobRepository.GetAllAsync();
            return jobs.Select(ToDTO).ToList();
        }

        public async Task<JobDTO?> GetByIdAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            return job == null ? null : ToDTO(job);
        }

        public async Task<JobDTO> CreateAsync(CreateJobDTO jobDTO)
        {
            var employer = await _employerRepository.GetByIdAsync(
                jobDTO.EmployerId);

            if (employer == null)
                throw new InvalidOperationException(
                    "The specified EmployerId does not exist.");

            var job = new Job
            {
                JobTitle = jobDTO.JobTitle,
                JobDescription = jobDTO.JobDescription,
                Department = jobDTO.Department,
                Location = jobDTO.Location,
                EmploymentType = jobDTO.EmploymentType,
                Salary = jobDTO.Salary,
                EmployerId = jobDTO.EmployerId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            return ToDTO(job);
        }

        public async Task<JobDTO?> UpdateAsync(
            int id, UpdateJobDTO jobDTO)
        {
            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                return null;

            var employer = await _employerRepository.GetByIdAsync(
                jobDTO.EmployerId);

            if (employer == null)
                throw new InvalidOperationException(
                    "The specified EmployerId does not exist.");

            job.JobTitle = jobDTO.JobTitle;
            job.JobDescription = jobDTO.JobDescription;
            job.Department = jobDTO.Department;
            job.Location = jobDTO.Location;
            job.EmploymentType = jobDTO.EmploymentType;
            job.Salary = jobDTO.Salary;
            job.EmployerId = jobDTO.EmployerId;
            job.IsActive = jobDTO.IsActive;
            job.UpdatedAt = DateTime.UtcNow;

            _jobRepository.Update(job);
            await _jobRepository.SaveChangesAsync();

            return ToDTO(job);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);

            if (job == null)
                return false;

            _jobRepository.Delete(job);
            await _jobRepository.SaveChangesAsync();

            return true;
        }
    }
}
