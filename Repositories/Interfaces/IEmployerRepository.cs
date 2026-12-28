
using NexorHire.Models.Employer;

namespace NexorHire.Repositories.Interfaces
{
    public interface IEmployerRepository
    {
        Task<List<Employer>> GetAllAsync(
            string? search,
            string? department,
            string sortBy,
            string sortOrder,
            int pageNumber,
            int pageSize);

        Task<int> GetTotalCountAsync(
            string? search,
            string? department);

        Task<Employer?> GetByIdAsync(int id);

        Task<Employer?> GetByEmailAsync(string email);

        Task<bool> EmailExistsAsync(
            string email,
            int? excludeEmployerId = null);

        Task AddAsync(Employer employer);

        void Update(Employer employer);

        void Delete(Employer employer);

        Task SaveChangesAsync();
    }
}
