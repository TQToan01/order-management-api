using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Application.Abstractions.Caching;

public sealed class CacheOptions
{
    public const string SectionName = "Cache";
    private const int MaxTimeToLiveSeconds = 86_400;

    [Range(1, MaxTimeToLiveSeconds)]
    public int ProductListTtlSeconds { get; init; } = 60;

    public TimeSpan ProductListTimeToLive => TimeSpan.FromSeconds(ProductListTtlSeconds);
}
