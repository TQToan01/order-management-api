using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions.Caching;

namespace OrderManagement.Infrastructure.Caching;

/// <summary>
/// JSON cache over <see cref="IDistributedCache"/> (Redis). Cache failures are logged and treated as misses so an
/// unavailable cache degrades performance, never correctness or availability.
/// </summary>
internal sealed partial class DistributedCacheService(IDistributedCache cache, ILogger<DistributedCacheService> logger)
    : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            var payload = await cache.GetAsync(key, cancellationToken);
            return payload is null ? null : JsonSerializer.Deserialize<T>(payload, SerializerOptions);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogReadFailed(logger, key, exception);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            var payload = JsonSerializer.SerializeToUtf8Bytes(value, SerializerOptions);
            var entryOptions = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = timeToLive };
            await cache.SetAsync(key, payload, entryOptions, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogWriteFailed(logger, key, exception);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Cache read failed for key {CacheKey}; treating as a miss")]
    private static partial void LogReadFailed(ILogger logger, string cacheKey, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Cache write failed for key {CacheKey}")]
    private static partial void LogWriteFailed(ILogger logger, string cacheKey, Exception exception);
}
