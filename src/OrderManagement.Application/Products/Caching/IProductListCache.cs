using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Products.GetProducts;

namespace OrderManagement.Application.Products.Caching;

/// <summary>
/// Cache for product list pages. Keys embed a version that is rotated on every product change, so all
/// cached pages are invalidated at once without enumerating keys.
/// </summary>
public interface IProductListCache
{
    /// <summary>
    /// Resolves the key for <paramref name="query"/> under the current version. Resolve it before reading the
    /// database so a concurrent invalidation can never store stale data under the new version.
    /// </summary>
    Task<string> GetKeyAsync(GetProductsQuery query, CancellationToken cancellationToken);

    Task<PagedResult<ProductResponse>?> GetAsync(string key, CancellationToken cancellationToken);

    Task SetAsync(string key, PagedResult<ProductResponse> page, CancellationToken cancellationToken);

    Task InvalidateAsync(CancellationToken cancellationToken);
}
