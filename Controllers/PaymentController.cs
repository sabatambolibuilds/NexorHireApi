
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Employer;
using NexorHire.Interfaces;

namespace NexorHire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentServices _paymentServices;

        public PaymentController(IPaymentServices paymentServices)
        {
            _paymentServices = paymentServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentServices.GetAllAsync();
            return Ok(payments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var payment = await _paymentServices.GetByIdAsync(id);

            if (payment == null)
                return NotFound(new { message = "Payment not found." });

            return Ok(payment);
        }

        [HttpGet("subscription/{subscriptionId}")]
        public async Task<IActionResult> GetPaymentsBySubscriptionId(
            int subscriptionId)
        {
            var payments =
                await _paymentServices.GetBySubscriptionIdAsync(subscriptionId);

            return Ok(payments);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(
            [FromBody] CreatePaymentDTO paymentDTO)
        {
            try
            {
                var payment = await _paymentServices.CreateAsync(paymentDTO);

                return CreatedAtAction(
                    nameof(GetPaymentById),
                    new { id = payment.PaymentId },
                    payment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdatePaymentStatus(
            int id,
            [FromQuery] string paymentStatus)
        {
            try
            {
                var payment = await _paymentServices.UpdateStatusAsync(
                    id, paymentStatus);

                if (payment == null)
                    return NotFound(new { message = "Payment not found." });

                return Ok(new
                {
                    message = "Payment status updated successfully.",
                    payment
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

