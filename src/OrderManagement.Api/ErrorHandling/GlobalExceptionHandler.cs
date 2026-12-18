using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Common.Exceptions;

namespace OrderManagement.Api.ErrorHandling;

/// <summary>
/// Last-resort handler: translates known infrastructure exceptions to ProblemDetails and turns anything else into
/// a generic 500 that never exposes exception details.
/// </summary>
internal sealed partial class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    private const int ClientClosedRequest = 499;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = ClientClosedRequest;
            return true;
        }

        var problem = CreateProblem(exception);
        LogException(exception, problem.Status!.Value);

        httpContext.Response.StatusCode = problem.Status.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem,
        });
    }

    private static ProblemDetails CreateProblem(Exception exception) => exception switch
    {
        ConflictException conflict => Problem(StatusCodes.Status409Conflict, "Conflict", conflict.Message, conflict.Code),
        BadHttpRequestException badRequest => Problem(
            badRequest.StatusCode,
            "Bad Request",
            "The request could not be processed.",
            ErrorCodes.BadRequest),
        _ => Problem(
            StatusCodes.Status500InternalServerError,
            "Internal Server Error",
            "An unexpected error occurred. Use the traceId when reporting the problem.",
            ErrorCodes.Unexpected),
    };

    private static ProblemDetails Problem(int status, string title, string detail, string code) =>
        new()
        {
            Status = status,
            Title = title,
            Detail = detail,
            Extensions = { [ProblemDetailsKeys.Code] = code },
        };

    private void LogException(Exception exception, int status)
    {
        if (status >= StatusCodes.Status500InternalServerError)
        {
            LogUnhandled(logger, exception);
        }
        else
        {
            LogHandled(logger, status, exception.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception while processing the request")]
    private static partial void LogUnhandled(ILogger logger, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Request failed with status {StatusCode}: {Reason}")]
    private static partial void LogHandled(ILogger logger, int statusCode, string reason);
}
