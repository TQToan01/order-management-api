using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Api.ErrorHandling;

internal static class ProblemDetailsSetup
{
    /// <summary>
    /// Every ProblemDetails response (use-case errors, model binding, status code pages, exceptions) carries a
    /// <c>traceId</c> for log correlation and a machine-readable <c>code</c>.
    /// </summary>
    public static IServiceCollection AddApiProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;
            problem.Extensions.TryAdd(
                ProblemDetailsKeys.TraceId,
                Activity.Current?.Id ?? context.HttpContext.TraceIdentifier);
            problem.Extensions.TryAdd(ProblemDetailsKeys.Code, DefaultCode(problem));
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }

    private static string DefaultCode(ProblemDetails problem) => problem switch
    {
        HttpValidationProblemDetails => ErrorCodes.Validation,
        { Status: StatusCodes.Status500InternalServerError } => ErrorCodes.Unexpected,
        _ => ErrorCodes.ForStatus(problem.Status ?? StatusCodes.Status500InternalServerError),
    };
}
