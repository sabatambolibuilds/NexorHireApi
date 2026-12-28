
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.Models.Employer;
using NexorHire.Repositories.Interfaces;

namespace NexorHire.Repositories.Implementations
{
    public class EmployerRepository : IEmployerRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployerRepository(ApplicationDbContext context)
        {
            _context = context;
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
            var query = _context.Employers
                .AsNoTracking()
                .AsQueryable();

            // Search by name or email
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.FullName.Contains(search) ||
                    e.Email.Contains(search));
            }

            // Filter by department
            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(e =>
                    e.Department == department);
            }

            bool descending = sortOrder.Equals(
                "desc", StringComparison.OrdinalIgnoreCase);

            // Sorting
            query = sortBy.ToLower() switch
            {
                "fullname" => descending
                    ? query.OrderByDescending(e => e.FullName)
                    : query.OrderBy(e => e.FullName),

                "email" => descending
                    ? query.OrderByDescending(e => e.Email)
                    : query.OrderBy(e => e.Email),

                "department" => descending
                    ? query.OrderByDescending(e => e.Department)
                    : query.OrderBy(e => e.Department),

                "createdat" => descending
                    ? query.OrderByDescending(e => e.CreatedAt)
                    : query.OrderBy(e => e.CreatedAt),

                "employerid" => descending
                    ? query.OrderByDescending(e => e.EmployerId)
                    : query.OrderBy(e => e.EmployerId),

                _ => query.OrderBy(e => e.EmployerId)
            };

            // Pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // Get total matching records
        public async Task<int> GetTotalCountAsync(
            string? search,
            string? department)
        {
            var query = _context.Employers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.FullName.Contains(search) ||
                    e.Email.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(department))
            {
                query = query.Where(e =>
                    e.Department == department);
            }

            return await query.CountAsync();
        }

        // Get employer by ID
        public async Task<Employer?> GetByIdAsync(int id)
        {
            return await _context.Employers.FindAsync(id);
        }

        // Get employer by email
        public async Task<Employer?> GetByEmailAsync(string email)
        {
            return await _context.Employers
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        // Check whether email already exists
        public async Task<bool> EmailExistsAsync(
            string email,
            int? excludeEmployerId = null)
        {
            var query = _context.Employers
                .Where(e => e.Email == email);

            if (excludeEmployerId.HasValue)
            {
                query = query.Where(e =>
                    e.EmployerId != excludeEmployerId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task AddAsync(Employer employer)
        {
            await _context.Employers.AddAsync(employer);
        }

        public void Update(Employer employer)
        {
            _context.Employers.Update(employer);
        }

        public void Delete(Employer employer)
        {
            _context.Employers.Remove(employer);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
