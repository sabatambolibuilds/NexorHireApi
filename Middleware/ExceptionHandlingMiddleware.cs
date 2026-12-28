
using System.Net;

namespace NexorHire.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private const string DuplicateEmailMessage =
        "An account with this email already exists.";

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            await WriteErrorResponseAsync(context, exception);
        }
    }

    private async Task WriteErrorResponseAsync(
        HttpContext context,
        Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            InvalidOperationException
                when exception.Message == DuplicateEmailMessage
                => ((int)HttpStatusCode.Conflict, DuplicateEmailMessage),

            ArgumentException
                => ((int)HttpStatusCode.BadRequest, exception.Message),

            _ => ((int)HttpStatusCode.InternalServerError,
                "An unexpected error occurred.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "An unhandled exception occurred while processing a request.");
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status code {StatusCode}.",
                statusCode);
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new ErrorResponse(
            false,
            statusCode,
            message));
    }

    private sealed record ErrorResponse(
        bool Success,
        int StatusCode,
        string Message);
}
