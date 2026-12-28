
using NexorHire.Interfaces;
using NexorHire.Models.Employer;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Services
{
    public class EmployerService : IEmployerService
    {
        private readonly IEmployerRepository _repository;

        public EmployerService(IEmployerRepository repository)
        {
            _repository = repository;
        }

        // Get employers with search, filtering, sorting and pagination
        public async Task<List<Employer>> GetAllAsync(
            string? search,
            string? department,
            string sortBy,
            string sortOrder,
            int pageNumber,
            int pageSize)
        {
            return await _repository.GetAllAsync(
                search,
                department,
                sortBy,
                sortOrder,
                pageNumber,
                pageSize);
        }

        public async Task<int> GetTotalCountAsync(
            string? search,
            string? department)
        {
            return await _repository.GetTotalCountAsync(
                search,
                department);
        }

        public async Task<Employer?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Employer> CreateAsync(Employer employer)
        {
            if (await _repository.EmailExistsAsync(employer.Email))
            {
                throw new InvalidOperationException(
                    "Employer email already exists.");
            }

            employer.CreatedAt = DateTime.UtcNow;

            await _repository.AddAsync(employer);
            await _repository.SaveChangesAsync();

            return employer;
        }

        public async Task<bool> UpdateAsync(
            int id,
            Employer employer)
        {
            var existingEmployer =
                await _repository.GetByIdAsync(id);

            if (existingEmployer == null)
                return false;

            bool emailExists =
                await _repository.EmailExistsAsync(
                    employer.Email, id);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Email is already used by another employer.");
            }

            existingEmployer.FullName = employer.FullName;
            existingEmployer.Email = employer.Email;
            existingEmployer.PhoneNumber = employer.PhoneNumber;
            existingEmployer.Address = employer.Address;
            existingEmployer.Designation = employer.Designation;
            existingEmployer.Department = employer.Department;
            existingEmployer.ProfileDescription = employer.ProfileDescription;
            existingEmployer.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingEmployer);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employer = await _repository.GetByIdAsync(id);

            if (employer == null)
                return false;

            _repository.Delete(employer);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _repository.EmailExistsAsync(email);
        }
    }
}
