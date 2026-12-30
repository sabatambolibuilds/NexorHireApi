namespace NexorHire.Services;

using NexorHire.Interfaces;

public sealed class EmailService(
    IHostEnvironment environment,
    ILogger<EmailService> logger) : IEmailService
{
    public Task SendVerificationCodeAsync(
        string email,
        string code,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "Email delivery is not configured outside Development.");
        }

        logger.LogInformation(
     "Development OTP for {Email} is {Code}.",
     email,
     code);

        return Task.CompletedTask;
    }
}
