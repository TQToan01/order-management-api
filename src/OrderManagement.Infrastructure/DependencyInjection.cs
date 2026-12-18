using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Caching;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Infrastructure.Caching;
using OrderManagement.Infrastructure.Configuration;
using OrderManagement.Infrastructure.Persistence;
using OrderManagement.Infrastructure.Persistence.Repositories;
using OrderManagement.Infrastructure.Time;

namespace OrderManagement.Infrastructure;

public static class DependencyInjection
{
    private const string CacheInstanceName = "order-management:";
    private const int DatabaseMaxRetryCount = 3;
    private static readonly TimeSpan DatabaseMaxRetryDelay = TimeSpan.FromSeconds(5);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatedOptions<ConnectionStringsOptions>(configuration, ConnectionStringsOptions.SectionName);
        services.AddValidatedOptions<DatabaseOptions>(configuration, DatabaseOptions.SectionName);
        services.AddValidatedOptions<CacheOptions>(configuration, CacheOptions.SectionName);

        services.AddPersistence();
        services.AddCaching();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }

    /// <summary>Applies migrations and seeds data as configured in <see cref="DatabaseOptions"/>.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(cancellationToken);
    }

    private static void AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<OrderManagementDbContext>((provider, options) =>
            options.UseNpgsql(
                provider.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value.Postgres,
                npgsql => npgsql.EnableRetryOnFailure(DatabaseMaxRetryCount, DatabaseMaxRetryDelay, errorCodesToAdd: null)));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<SampleDataSeeder>();
        services.AddScoped<DatabaseInitializer>();
    }

    private static void AddCaching(this IServiceCollection services)
    {
        services.AddStackExchangeRedisCache(_ => { });
        services.AddOptions<RedisCacheOptions>()
            .Configure<IOptions<ConnectionStringsOptions>>((options, connectionStrings) =>
            {
                options.Configuration = connectionStrings.Value.Redis;
                options.InstanceName = CacheInstanceName;
            });

        services.AddSingleton<ICacheService, DistributedCacheService>();
    }

    private static void AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        where TOptions : class =>
        services.AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
}
