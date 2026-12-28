
using Microsoft.EntityFrameworkCore;
using NexorHire.Enums;
using NexorHire.Models.Employer;

namespace NexorHire.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context)
        {
            var plans = new List<SubscriptionPlan>
            {
                new SubscriptionPlan
                {
                    PlanName = "Free",
                    SubscriptionType = SubscriptionType.Free,
                    Price = 0,
                    DurationInDays = 30,
                    JobPostingLimit = 2,
                    Description = "Free plan with up to 2 job postings.",
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    PlanName = "Basic",
                    SubscriptionType = SubscriptionType.Basic,
                    Price = 499,
                    DurationInDays = 30,
                    JobPostingLimit = 10,
                    Description = "Basic plan with up to 10 job postings.",
                    IsActive = true
                },
                new SubscriptionPlan
                {
                    PlanName = "Premium",
                    SubscriptionType = SubscriptionType.Premium,
                    Price = 999,
                    DurationInDays = 30,
                    JobPostingLimit = -1,
                    Description = "Premium plan with unlimited job postings.",
                    IsActive = true
                }
            };

            foreach (var plan in plans)
            {
                bool exists = await context.SubscriptionPlans
                    .AnyAsync(p => p.SubscriptionType == plan.SubscriptionType);

                if (!exists)
                {
                    context.SubscriptionPlans.Add(plan);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}

