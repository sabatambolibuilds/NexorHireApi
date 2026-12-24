using System.Net;

namespace NexorHire.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private const string DuplicateEmailMessage =
        "An account with this email already exists.";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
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
            logger.LogError(exception, "An unhandled exception occurred while processing a request.");
        }
        else
        {
            logger.LogWarning(
                "Authentication request failed with status code {StatusCode}.",
                statusCode);
        }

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
