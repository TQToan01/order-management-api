using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Infrastructure.Configuration;

/// <summary>Required connection strings, bound from <c>ConnectionStrings</c> (env: <c>ConnectionStrings__Postgres</c>, ...).</summary>
public sealed class ConnectionStringsOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required(AllowEmptyStrings = false)]
    public string Postgres { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Redis { get; init; } = string.Empty;
}
