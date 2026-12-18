namespace OrderManagement.Domain.Common;

/// <summary>Classifies an <see cref="Error"/> so outer layers can translate it (e.g. to an HTTP status).</summary>
public enum ErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict,
}
