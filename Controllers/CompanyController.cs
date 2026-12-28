
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;

namespace NexorHire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        // 1. Create Company
        [HttpPost]
        public async Task<IActionResult> CreateCompany(
            [FromBody] CompanyDTO companyDTO)
        {
            try
            {
                var company = await _companyService.CreateAsync(companyDTO);

                return CreatedAtAction(
                    nameof(GetCompanyById),
                    new { id = company.CompanyId },
                    company);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. Get All Companies
        [HttpGet]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _companyService.GetAllAsync();

            return Ok(companies);
        }

        // 3. Get Company By ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _companyService.GetByIdAsync(id);

            if (company == null)
            {
                return NotFound(new
                {
                    message = "Company not found."
                });
            }

            return Ok(company);
        }

        // 4. Update Company
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(
            int id,
            [FromBody] CompanyDTO companyDTO)
        {
            try
            {
                var company = await _companyService.UpdateAsync(
                    id, companyDTO);

                if (company == null)
                {
                    return NotFound(new
                    {
                        message = "Company not found."
                    });
                }

                return Ok(new
                {
                    message = "Company updated successfully.",
                    company
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. Delete Company
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            bool deleted = await _companyService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Company not found."
                });
            }

            return Ok(new
            {
                message = "Company deleted successfully."
            });
        }
    }
}

