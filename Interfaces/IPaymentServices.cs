
using NexorHire.DTOs.Employer;

namespace NexorHire.Interfaces
{
    public interface IPaymentServices
    {
        Task<List<PaymentDTO>> GetAllAsync();

        Task<PaymentDTO?> GetByIdAsync(int id);

        Task<List<PaymentDTO>> GetBySubscriptionIdAsync(int subscriptionId);

        Task<PaymentDTO> CreateAsync(CreatePaymentDTO paymentDTO);

        Task<PaymentDTO?> UpdateStatusAsync(int id, string paymentStatus);
    }
}
