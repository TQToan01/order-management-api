namespace OrderManagement.Application.Common.Exceptions;

/// <summary>
/// Raised by persistence when a commit loses a race (optimistic concurrency, unique or reference constraint).
/// Clients may retry the request; the API translates it to HTTP 409.
/// </summary>
public sealed class ConflictException(string code, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public const string ConcurrencyCode = "Concurrency.Conflict";
    public const string UniqueViolationCode = "Persistence.UniqueViolation";
    public const string ReferenceViolationCode = "Persistence.ReferenceViolation";

    public string Code { get; } = code;
}
