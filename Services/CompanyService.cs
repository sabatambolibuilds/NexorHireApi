

using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;
using NexorHire.Models.Employer;

namespace NexorHire.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ApplicationDbContext _context;

        public CompanyService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Convert Company model into CompanyDTO
        private static CompanyDTO ToDTO(Company company)
        {
            return new CompanyDTO
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                Industry = company.Industry,
                Website = company.Website,
                Description = company.Description,
                Address = company.Address,
                ContactEmail = company.ContactEmail,
                ContactPhone = company.ContactPhone,
                EmployerId = company.EmployerId,
                CreatedAt = company.CreatedAt,
                UpdatedAt = company.UpdatedAt
            };
        }

        // Get all companies
        public async Task<List<CompanyDTO>> GetAllAsync()
        {
            var companies = await _context.Companies
                .AsNoTracking()
                .ToListAsync();

            return companies.Select(ToDTO).ToList();
        }

        // Get company by ID
        public async Task<CompanyDTO?> GetByIdAsync(int id)
        {
            var company = await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            return company == null ? null : ToDTO(company);
        }

        // Create company
        public async Task<CompanyDTO> CreateAsync(CompanyDTO companyDTO)
        {
            bool employerExists = await _context.Employers
                .AnyAsync(e => e.EmployerId == companyDTO.EmployerId);

            if (!employerExists)
            {
                throw new InvalidOperationException(
                    "Employer not found.");
            }

            var company = new Company
            {
                CompanyName = companyDTO.CompanyName,
                Industry = companyDTO.Industry,
                Website = companyDTO.Website,
                Description = companyDTO.Description,
                Address = companyDTO.Address,
                ContactEmail = companyDTO.ContactEmail,
                ContactPhone = companyDTO.ContactPhone,
                EmployerId = companyDTO.EmployerId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();

            return ToDTO(company);
        }

        // Update company
        public async Task<CompanyDTO?> UpdateAsync(
            int id,
            CompanyDTO companyDTO)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
                return null;

            bool employerExists = await _context.Employers
                .AnyAsync(e => e.EmployerId == companyDTO.EmployerId);

            if (!employerExists)
            {
                throw new InvalidOperationException(
                    "Employer not found.");
            }

            company.CompanyName = companyDTO.CompanyName;
            company.Industry = companyDTO.Industry;
            company.Website = companyDTO.Website;
            company.Description = companyDTO.Description;
            company.Address = companyDTO.Address;
            company.ContactEmail = companyDTO.ContactEmail;
            company.ContactPhone = companyDTO.ContactPhone;
            company.EmployerId = companyDTO.EmployerId;
            company.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ToDTO(company);
        }

        // Delete company
        public async Task<bool> DeleteAsync(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
                return false;

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
