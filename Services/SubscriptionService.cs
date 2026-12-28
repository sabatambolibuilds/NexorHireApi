
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;
using NexorHire.Models.Employer;

namespace NexorHire.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionService(ApplicationDbContext context)
        {
            _context = context;
        }

        private static SubscriptionDTO ToDTO(Subscription subscription)
        {
            return new SubscriptionDTO
            {
                SubscriptionId = subscription.SubscriptionId,
                EmployerId = subscription.EmployerId,
                SubscriptionPlanId = subscription.SubscriptionPlanId,
                PlanName = subscription.SubscriptionPlan.PlanName,
                SubscriptionType = subscription.SubscriptionPlan.SubscriptionType.ToString(),
                Price = subscription.SubscriptionPlan.Price,
                DurationInDays = subscription.SubscriptionPlan.DurationInDays,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                Status = subscription.Status
            };
        }

        public async Task<List<SubscriptionDTO>> GetAllAsync()
        {
            var subscriptions = await _context.Subscriptions
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .ToListAsync();

            return subscriptions.Select(ToDTO).ToList();
        }

        public async Task<SubscriptionDTO?> GetByIdAsync(int id)
        {
            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubscriptionId == id);

            return subscription == null ? null : ToDTO(subscription);
        }

        public async Task<List<SubscriptionDTO>> GetByEmployerIdAsync(int employerId)
        {
            var subscriptions = await _context.Subscriptions
                .Include(s => s.SubscriptionPlan)
                .AsNoTracking()
                .Where(s => s.EmployerId == employerId)
                .ToListAsync();

            return subscriptions.Select(ToDTO).ToList();
        }

        public async Task<SubscriptionDTO> CreateAsync(
            int employerId,
            int subscriptionPlanId)
        {
            bool employerExists = await _context.Employers
                .AnyAsync(e => e.EmployerId == employerId);

            if (!employerExists)
                throw new InvalidOperationException("Employer not found.");

            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p =>
                    p.SubscriptionPlanId == subscriptionPlanId && p.IsActive);

            if (plan == null)
                throw new InvalidOperationException("Active subscription plan not found.");

            var startDate = DateTime.UtcNow;

            var subscription = new Subscription
            {
                EmployerId = employerId,
                SubscriptionPlanId = subscriptionPlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationInDays),
                Status = "Active",
                CreatedAt = startDate
            };

            await _context.Subscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();

            await _context.Entry(subscription)
                .Reference(s => s.SubscriptionPlan)
                .LoadAsync();

            return ToDTO(subscription);
        }

        public async Task<SubscriptionDTO?> UpdateStatusAsync(
            int id,
            string status)
        {
            var allowedStatuses = new[]
            {
                "Active",
                "Expired",
                "Cancelled",
                "Pending"
            };

            if (!allowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Invalid subscription status.");

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.SubscriptionId == id);

            if (subscription == null)
                return null;

            subscription.Status = allowedStatuses.First(
                s => s.Equals(status, StringComparison.OrdinalIgnoreCase));

            await _context.SaveChangesAsync();

            return ToDTO(subscription);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == id);

            if (subscription == null)
                return false;

            _context.Subscriptions.Remove(subscription);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

