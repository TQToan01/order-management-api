using FluentValidation;
using FluentValidation.Results;

namespace OrderManagement.Application.Common.Validation;

internal static class RequestValidator
{
    public static async Task<ValidationError?> ValidateAsync<TRequest>(
        IEnumerable<IValidator<TRequest>> validators,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            failures.AddRange(result.Errors);
        }

        return failures.Count == 0 ? null : ValidationError.FromFailures(failures);
    }
}
