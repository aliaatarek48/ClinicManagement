using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClinicManagement.Api.Exceptions;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        // Broken business rules are expected; anything else is a bug and goes to the log with its traceId.
        if (exception is not AppException)
            logger.LogError(exception, "Unhandled exception for {Method} {Path} (traceId {TraceId})",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

        var problem = exception is AppException app
            ? new ProblemDetails
            {
                Status = app.StatusCode,
                Title = ReasonPhrases.GetReasonPhrase(app.StatusCode),
                Detail = app.Message
            }
            : new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred."
            };

        context.Response.StatusCode = problem.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}
