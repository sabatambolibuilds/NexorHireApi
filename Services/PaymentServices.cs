
using Microsoft.EntityFrameworkCore;
using NexorHire.Data;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;
using NexorHire.Models.Employer;

namespace NexorHire.Services
{
    public class PaymentServices : IPaymentServices
    {
        private readonly ApplicationDbContext _context;

        public PaymentServices(ApplicationDbContext context)
        {
            _context = context;
        }

        private static PaymentDTO ToDTO(Payment payment)
        {
            return new PaymentDTO
            {
                PaymentId = payment.PaymentId,
                SubscriptionId = payment.SubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                PaymentStatus = payment.PaymentStatus,
                PaymentMethod = payment.PaymentMethod,
                TransactionReference = payment.TransactionReference,
                PaymentDate = payment.PaymentDate,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task<List<PaymentDTO>> GetAllAsync()
        {
            var payments = await _context.Payments
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return payments.Select(ToDTO).ToList();
        }

        public async Task<PaymentDTO?> GetByIdAsync(int id)
        {
            var payment = await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            return payment == null ? null : ToDTO(payment);
        }

        public async Task<List<PaymentDTO>> GetBySubscriptionIdAsync(
            int subscriptionId)
        {
            var payments = await _context.Payments
                .AsNoTracking()
                .Where(p => p.SubscriptionId == subscriptionId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return payments.Select(ToDTO).ToList();
        }

        public async Task<PaymentDTO> CreateAsync(
            CreatePaymentDTO paymentDTO)
        {
            bool subscriptionExists = await _context.Subscriptions
                .AnyAsync(s => s.SubscriptionId == paymentDTO.SubscriptionId);

            if (!subscriptionExists)
                throw new InvalidOperationException("Subscription not found.");

            var payment = new Payment
            {
                SubscriptionId = paymentDTO.SubscriptionId,
                Amount = paymentDTO.Amount,
                Currency = paymentDTO.Currency,
                PaymentStatus = "Pending",
                PaymentMethod = paymentDTO.PaymentMethod,
                TransactionReference = paymentDTO.TransactionReference,
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return ToDTO(payment);
        }

        public async Task<PaymentDTO?> UpdateStatusAsync(
            int id,
            string paymentStatus)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Paid",
                "Failed",
                "Refunded"
            };

            if (!allowedStatuses.Contains(
                paymentStatus,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Invalid payment status.");
            }

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return null;

            payment.PaymentStatus = allowedStatuses.First(
                s => s.Equals(
                    paymentStatus,
                    StringComparison.OrdinalIgnoreCase));

            await _context.SaveChangesAsync();

            return ToDTO(payment);
        }
    }
}
