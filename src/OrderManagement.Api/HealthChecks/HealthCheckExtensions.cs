using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using OrderManagement.Infrastructure.Configuration;

namespace OrderManagement.Api.HealthChecks;

internal static class HealthCheckExtensions
{
    public const string BasePath = "/health";
    public const string LivePath = BasePath + "/live";
    public const string ReadyPath = BasePath + "/ready";
    private const string ReadyTag = "ready";
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(5);

    public static IServiceCollection AddApiHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddNpgSql(
                provider => ConnectionStrings(provider).Postgres,
                name: "postgres",
                tags: [ReadyTag],
                timeout: CheckTimeout)
            .AddRedis(
                provider => ConnectionStrings(provider).Redis,
                name: "redis",
                tags: [ReadyTag],
                timeout: CheckTimeout);
        return services;
    }

    /// <summary>Liveness runs no dependency checks; readiness verifies PostgreSQL and Redis.</summary>
    public static WebApplication MapApiHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks(LivePath, new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        });
        app.MapHealthChecks(ReadyPath, new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains(ReadyTag),
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        });
        return app;
    }

    private static ConnectionStringsOptions ConnectionStrings(IServiceProvider provider) =>
        provider.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value;
}
