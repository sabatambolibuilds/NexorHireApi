
using NexorHire.Models.Employer;

namespace NexorHire.Interfaces
{
    public interface IEmployerService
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

        Task<Employer> CreateAsync(Employer employer);

        Task<bool> UpdateAsync(int id, Employer employer);

        Task<bool> DeleteAsync(int id);

        Task<bool> EmailExistsAsync(string email);
    }
}
