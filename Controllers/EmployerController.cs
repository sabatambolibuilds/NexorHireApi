
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;
using NexorHire.Models.Employer;

namespace NexorHire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployerController : ControllerBase
    {
        private readonly IEmployerService _employerService;

        public EmployerController(IEmployerService employerService)
        {
            _employerService = employerService;
        }

        // Convert Employer model into EmployerDTO
        private static EmployerDTO ToEmployerDTO(Employer employer)
        {
            return new EmployerDTO
            {
                EmployerId = employer.EmployerId,
                FullName = employer.FullName,
                Email = employer.Email,
                PhoneNumber = employer.PhoneNumber,
                Address = employer.Address,
                Designation = employer.Designation,
                Department = employer.Department,
                ProfileDescription = employer.ProfileDescription,
                CreatedAt = employer.CreatedAt,
                UpdatedAt = employer.UpdatedAt
            };
        }

        // 1. Create Employer
        [HttpPost]
        public async Task<IActionResult> CreateEmployer(
            [FromBody] CreateEmployerDTO dto)
        {
            var employer = new Employer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Designation = dto.Designation,
                Department = dto.Department,
                ProfileDescription = dto.ProfileDescription
            };

            try
            {
                await _employerService.CreateAsync(employer);

                return CreatedAtAction(
                    nameof(GetEmployerById),
                    new { id = employer.EmployerId },
                    ToEmployerDTO(employer));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // 2. Get All Employers with Search, Filter, Sorting and Pagination
        [HttpGet]
        public async Task<IActionResult> GetAllEmployers(
            string? search,
            string? department,
            string sortBy = "EmployerId",
            string sortOrder = "asc",
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "Page number must be greater than zero and page size must be between 1 and 100."
                });
            }

            string[] allowedSortFields =
            {
                "fullname",
                "email",
                "department",
                "createdat",
                "employerid"
            };

            if (!allowedSortFields.Contains(sortBy.ToLower()))
            {
                return BadRequest(new
                {
                    message = "Invalid sortBy value. Use FullName, Email, Department, CreatedAt or EmployerId."
                });
            }

            if (!sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    message = "Invalid sortOrder. Use asc or desc."
                });
            }

            var employers = await _employerService.GetAllAsync(
                search,
                department,
                sortBy,
                sortOrder,
                pageNumber,
                pageSize);

            int totalRecords = await _employerService.GetTotalCountAsync(
                search,
                department);

            var result = employers
                .Select(ToEmployerDTO)
                .ToList();

            return Ok(new
            {
                totalRecords,
                pageNumber,
                pageSize,
                totalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize),
                sortBy,
                sortOrder,
                employers = result
            });
        }

        // 3. Get Employer By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployerById(int id)
        {
            var employer = await _employerService.GetByIdAsync(id);

            if (employer == null)
            {
                return NotFound(new
                {
                    message = "Employer not found."
                });
            }

            return Ok(ToEmployerDTO(employer));
        }

        // 4. Update Employer
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployer(
            int id,
            [FromBody] UpdateEmployerDTO dto)
        {
            var employer = new Employer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Designation = dto.Designation,
                Department = dto.Department,
                ProfileDescription = dto.ProfileDescription
            };

            try
            {
                bool updated = await _employerService.UpdateAsync(id, employer);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Employer not found."
                    });
                }

                var updatedEmployer =
                    await _employerService.GetByIdAsync(id);

                return Ok(new
                {
                    message = "Employer profile updated successfully.",
                    employer = ToEmployerDTO(updatedEmployer!)
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // 5. Delete Employer
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployer(int id)
        {
            bool deleted = await _employerService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Employer not found."
                });
            }

            return Ok(new
            {
                message = "Employer deleted successfully."
            });
        }
    }
}
