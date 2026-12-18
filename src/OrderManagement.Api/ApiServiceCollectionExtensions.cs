using Asp.Versioning;
using OrderManagement.Api.ErrorHandling;
using OrderManagement.Api.HealthChecks;
using OrderManagement.Api.OpenApi;

namespace OrderManagement.Api;

internal static class ApiServiceCollectionExtensions
{
    private const int CurrentMajorVersion = 1;

    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddApiProblemDetails();
        services.AddApiDocumentation();
        services.AddApiHealthChecks();
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(CurrentMajorVersion);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });
        return services;
    }
}
