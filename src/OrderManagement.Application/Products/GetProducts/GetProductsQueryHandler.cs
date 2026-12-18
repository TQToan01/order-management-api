using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;

namespace OrderManagement.Application.Products.GetProducts;

internal sealed class GetProductsQueryHandler(IProductRepository products, IProductListCache productListCache)
    : IQueryHandler<GetProductsQuery, PagedResult<ProductResponse>>
{
    public async Task<Result<PagedResult<ProductResponse>>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        var cacheKey = await productListCache.GetKeyAsync(query, cancellationToken);
        var cached = await productListCache.GetAsync(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var page = await products.GetPageAsync(query.Search?.Trim(), query.Page, query.PageSize, cancellationToken);
        var response = page.Map(product => product.ToResponse());
        await productListCache.SetAsync(cacheKey, response, cancellationToken);
        return response;
    }
}
