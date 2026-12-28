
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;

namespace NexorHire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateJob(
            [FromBody] CreateJobDTO jobDTO)
        {
            try
            {
                var job = await _jobService.CreateAsync(jobDTO);

                return CreatedAtAction(
                    nameof(GetJobById),
                    new { id = job.JobId },
                    job);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobs()
        {
            var jobs = await _jobService.GetAllAsync();
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJobById(int id)
        {
            var job = await _jobService.GetByIdAsync(id);

            if (job == null)
                return NotFound(new { message = "Job not found." });

            return Ok(job);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(
            int id,
            [FromBody] UpdateJobDTO jobDTO)
        {
            try
            {
                var job = await _jobService.UpdateAsync(id, jobDTO);

                if (job == null)
                    return NotFound(new { message = "Job not found." });

                return Ok(new
                {
                    message = "Job updated successfully.",
                    job
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            bool deleted = await _jobService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Job not found." });

            return Ok(new { message = "Job deleted successfully." });
        }
    }
}
