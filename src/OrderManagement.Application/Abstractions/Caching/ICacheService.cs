namespace OrderManagement.Application.Abstractions.Caching;

/// <summary>Distributed cache for serializable values; implementations must not fail the request when the cache is unavailable.</summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
        where T : class;

    Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken)
        where T : class;
}
