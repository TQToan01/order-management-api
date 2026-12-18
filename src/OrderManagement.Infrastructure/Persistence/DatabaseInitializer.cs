using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace OrderManagement.Infrastructure.Persistence;

/// <summary>
/// Applies migrations (retrying while the database container is still starting) and seeds development data,
/// according to <see cref="DatabaseOptions"/>.
/// </summary>
internal sealed partial class DatabaseInitializer(
    OrderManagementDbContext dbContext,
    SampleDataSeeder seeder,
    IOptions<DatabaseOptions> options,
    IHostEnvironment environment,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (settings.MigrateOnStartup)
        {
            await MigrateWithRetryAsync(settings, cancellationToken);
        }

        if (settings.SeedSampleData && environment.IsDevelopment())
        {
            await seeder.SeedAsync(cancellationToken);
        }
    }

    private async Task MigrateWithRetryAsync(DatabaseOptions settings, CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromSeconds(settings.MigrationRetryDelaySeconds);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await dbContext.Database.MigrateAsync(cancellationToken);
                LogMigrated(logger);
                return;
            }
            catch (Exception exception) when (exception is not OperationCanceledException
                                              && attempt < settings.MigrationMaxAttempts)
            {
                LogMigrationRetry(logger, attempt, settings.MigrationMaxAttempts, delay.TotalSeconds, exception);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Database migrations applied")]
    private static partial void LogMigrated(ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Database migration attempt {Attempt}/{MaxAttempts} failed; retrying in {DelaySeconds}s")]
    private static partial void LogMigrationRetry(
        ILogger logger,
        int attempt,
        int maxAttempts,
        double delaySeconds,
        Exception exception);
}
