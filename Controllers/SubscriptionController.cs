
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.Interfaces;

namespace NexorHire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ApplicationDbContext _context;

        public SubscriptionController(
            ISubscriptionService subscriptionService,
            ApplicationDbContext context)
        {
            _subscriptionService = subscriptionService;
            _context = context;
        }

        // Get all available subscription plans
        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _context.SubscriptionPlans
                .Where(p => p.IsActive)
                .OrderBy(p => p.Price)
                .Select(p => new
                {
                    p.SubscriptionPlanId,
                    p.PlanName,
                    SubscriptionType = p.SubscriptionType.ToString(),
                    p.Price,
                    p.DurationInDays,
                    p.JobPostingLimit,
                    p.Description
                })
                .ToListAsync();

            return Ok(plans);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subscriptions = await _subscriptionService.GetAllAsync();
            return Ok(subscriptions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var subscription = await _subscriptionService.GetByIdAsync(id);

            if (subscription == null)
                return NotFound(new { message = "Subscription not found." });

            return Ok(subscription);
        }

        [HttpGet("employer/{employerId}")]
        public async Task<IActionResult> GetByEmployerId(int employerId)
        {
            var subscriptions =
                await _subscriptionService.GetByEmployerIdAsync(employerId);

            return Ok(subscriptions);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromQuery] int employerId,
            [FromQuery] int subscriptionPlanId)
        {
            try
            {
                var subscription = await _subscriptionService.CreateAsync(
                    employerId, subscriptionPlanId);

                return Ok(subscription);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] string status)
        {
            try
            {
                var subscription =
                    await _subscriptionService.UpdateStatusAsync(id, status);

                if (subscription == null)
                    return NotFound(new { message = "Subscription not found." });

                return Ok(subscription);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _subscriptionService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Subscription not found." });

            return Ok(new { message = "Subscription deleted successfully." });
        }
    }
}

