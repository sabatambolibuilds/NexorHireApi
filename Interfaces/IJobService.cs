
using NexorHire.DTOs.Employer;

namespace NexorHire.Interfaces
{
    public interface IJobService
    {
        Task<List<JobDTO>> GetAllAsync();
        Task<JobDTO?> GetByIdAsync(int id);
        Task<JobDTO> CreateAsync(CreateJobDTO jobDTO);
        Task<JobDTO?> UpdateAsync(int id, UpdateJobDTO jobDTO);
        Task<bool> DeleteAsync(int id);
    }
}
