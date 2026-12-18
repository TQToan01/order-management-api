using System.Globalization;
using OrderManagement.Application.Common.Validation;

namespace OrderManagement.Api.ErrorHandling;

/// <summary>Error codes for problems raised by the API host rather than by a use case.</summary>
internal static class ErrorCodes
{
    public const string Unexpected = "Server.Unexpected";
    public const string BadRequest = "Request.Invalid";
    public const string Validation = ValidationError.ErrorCode;

    public static string ForStatus(int statusCode) =>
        string.Create(CultureInfo.InvariantCulture, $"Http.{statusCode}");
}
