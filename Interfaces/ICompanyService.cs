
using NexorHire.DTOs.Employer;

namespace NexorHire.Interfaces
{
    public interface ICompanyService
    {
        Task<List<CompanyDTO>> GetAllAsync();

        Task<CompanyDTO?> GetByIdAsync(int id);

        Task<CompanyDTO> CreateAsync(CompanyDTO companyDTO);

        Task<CompanyDTO?> UpdateAsync(int id, CompanyDTO companyDTO);

        Task<bool> DeleteAsync(int id);
    }
}

