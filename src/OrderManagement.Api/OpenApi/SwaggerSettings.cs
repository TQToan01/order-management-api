namespace OrderManagement.Api.OpenApi;

/// <summary>Bound from the <c>Swagger</c> section; Swagger is always on in Development.</summary>
public sealed class SwaggerSettings
{
    public const string SectionName = "Swagger";

    public bool Enabled { get; init; }
}
