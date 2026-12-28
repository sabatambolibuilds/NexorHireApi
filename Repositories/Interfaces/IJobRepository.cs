

using NexorHire.Models.Employer;

namespace NexorHire.Repositories.Interfaces
{
    public interface IJobRepository
    {
        Task<List<Job>> GetAllAsync();
        Task<Job?> GetByIdAsync(int id);
        Task AddAsync(Job job);
        void Update(Job job);
        void Delete(Job job);
        Task SaveChangesAsync();
    }
}
