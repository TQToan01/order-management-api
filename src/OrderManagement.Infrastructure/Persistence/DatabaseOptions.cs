using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Infrastructure.Persistence;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    private const int MaxAttempts = 100;
    private const int MaxRetryDelaySeconds = 300;

    /// <summary>Apply pending EF Core migrations when the application starts.</summary>
    public bool MigrateOnStartup { get; init; }

    /// <summary>Insert sample products into an empty database (honoured in the Development environment only).</summary>
    public bool SeedSampleData { get; init; }

    [Range(1, MaxAttempts)]
    public int MigrationMaxAttempts { get; init; } = 10;

    [Range(1, MaxRetryDelaySeconds)]
    public int MigrationRetryDelaySeconds { get; init; } = 5;
}
