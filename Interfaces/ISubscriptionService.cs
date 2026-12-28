
using NexorHire.DTOs.Employer;

namespace NexorHire.Interfaces
{
    public interface ISubscriptionService
    {
        Task<List<SubscriptionDTO>> GetAllAsync();
        Task<SubscriptionDTO?> GetByIdAsync(int id);
        Task<List<SubscriptionDTO>> GetByEmployerIdAsync(int employerId);
        Task<SubscriptionDTO> CreateAsync(int employerId, int subscriptionPlanId);
        Task<SubscriptionDTO?> UpdateStatusAsync(int id, string status);
        Task<bool> DeleteAsync(int id);
    }
}

