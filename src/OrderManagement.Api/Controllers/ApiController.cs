using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using OrderManagement.Api.ErrorHandling;
using OrderManagement.Application.Common.Validation;
using OrderManagement.Domain.Common;

namespace OrderManagement.Api.Controllers;

/// <summary>Base controller that converts failed <see cref="Result"/>s into RFC 7807 ProblemDetails.</summary>
[ApiController]
public abstract class ApiController : ControllerBase
{
    protected IActionResult ToActionResult<T>(Result<T> result, Func<T, IActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : ErrorResult(result.Error);

    protected IActionResult ToActionResult(Result result, Func<IActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess() : ErrorResult(result.Error);

    private ObjectResult ErrorResult(Error error)
    {
        var status = ToStatusCode(error.Type);
        var problem = error is ValidationError validation
            ? ProblemDetailsFactory.CreateValidationProblemDetails(
                HttpContext,
                ToModelState(validation),
                status,
                detail: validation.Message)
            : ProblemDetailsFactory.CreateProblemDetails(HttpContext, status, detail: error.Message);

        problem.Extensions[ProblemDetailsKeys.Code] = error.Code;
        return new ObjectResult(problem) { StatusCode = status };
    }

    private static int ToStatusCode(ErrorType type) => type switch
    {
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest,
    };

    private static ModelStateDictionary ToModelState(ValidationError error)
    {
        var modelState = new ModelStateDictionary();
        foreach (var (property, messages) in error.Errors)
        {
            foreach (var message in messages)
            {
                modelState.AddModelError(ToJsonPath(property), message);
            }
        }

        return modelState;
    }

    /// <summary>Converts a validator property path (Items[0].ProductId) to the JSON naming used by clients.</summary>
    private static string ToJsonPath(string propertyPath) =>
        string.Join('.', propertyPath.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
