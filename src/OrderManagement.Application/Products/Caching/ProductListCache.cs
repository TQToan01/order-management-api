using System.Globalization;
using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Caching;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Products.GetProducts;

namespace OrderManagement.Application.Products.Caching;

internal sealed class ProductListCache(ICacheService cache, IOptions<CacheOptions> options) : IProductListCache
{
    public const string VersionKey = "products:list:version";
    private const string KeyPrefix = "products:list";
    private const string InitialVersion = "initial";

    /// <summary>Outlives every list entry so an expired version can never resurrect old pages.</summary>
    private static readonly TimeSpan VersionTimeToLive = TimeSpan.FromDays(1);

    public async Task<string> GetKeyAsync(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var version = await cache.GetAsync<string>(VersionKey, cancellationToken) ?? InitialVersion;
        var search = query.Search?.Trim().ToUpperInvariant() ?? string.Empty;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{KeyPrefix}:{version}:page={query.Page}:size={query.PageSize}:search={search}");
    }

    public Task<PagedResult<ProductResponse>?> GetAsync(string key, CancellationToken cancellationToken) =>
        cache.GetAsync<PagedResult<ProductResponse>>(key, cancellationToken);

    public Task SetAsync(string key, PagedResult<ProductResponse> page, CancellationToken cancellationToken) =>
        cache.SetAsync(key, page, options.Value.ProductListTimeToLive, cancellationToken);

    public Task InvalidateAsync(CancellationToken cancellationToken) =>
        cache.SetAsync(VersionKey, Guid.NewGuid().ToString("N"), VersionTimeToLive, cancellationToken);
}
