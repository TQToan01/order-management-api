using FluentValidation.Results;
using OrderManagement.Domain.Common;

namespace OrderManagement.Application.Common.Validation;

/// <summary>Request validation failure carrying messages grouped by property name.</summary>
public sealed record ValidationError : Error
{
    public const string ErrorCode = "Validation.Failed";

    private ValidationError(IReadOnlyDictionary<string, string[]> errors)
        : base(ErrorCode, "One or more validation errors occurred.", ErrorType.Validation)
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public static ValidationError FromFailures(IEnumerable<ValidationFailure> failures) =>
        new(failures
            .GroupBy(failure => failure.PropertyName, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Select(failure => failure.ErrorMessage).Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal));
}
