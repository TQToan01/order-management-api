using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Products;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Application.Products.GetProducts;
using OrderManagement.Application.UnitTests.TestDoubles;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.UnitTests.Products;

public sealed class GetProductsQueryHandlerTests
{
    private const string CacheKey = "products:list:v1:page=1";
    private static readonly GetProductsQuery Query = new(1, 20, "key");

    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IProductListCache _productListCache = Substitute.For<IProductListCache>();
    private readonly GetProductsQueryHandler _handler;

    public GetProductsQueryHandlerTests()
    {
        _productListCache.GetKeyAsync(Query, Arg.Any<CancellationToken>()).Returns(CacheKey);
        _handler = new GetProductsQueryHandler(_products, _productListCache);
    }

    [Fact]
    public async Task HandleAsync_OnCacheHit_ReturnsCachedPageWithoutQueryingDatabase()
    {
        var cached = new PagedResult<ProductResponse>([], 1, 20, 0);
        _productListCache.GetAsync(CacheKey, Arg.Any<CancellationToken>()).Returns(cached);

        var result = await _handler.HandleAsync(Query, CancellationToken.None);

        result.Value.Should().BeSameAs(cached);
        await _products.DidNotReceiveWithAnyArgs().GetPageAsync(default, default, default, default);
    }

    [Fact]
    public async Task HandleAsync_OnCacheMiss_QueriesDatabaseAndCachesUnderResolvedKey()
    {
        var product = TestProducts.Create("KEY-1");
        _products.GetPageAsync("key", 1, 20, Arg.Any<CancellationToken>())
            .Returns(new PagedResult<Product>([product], 1, 20, 1));

        var result = await _handler.HandleAsync(Query, CancellationToken.None);

        result.Value.Items.Should().ContainSingle(item => item.Id == product.Id);
        result.Value.TotalPages.Should().Be(1);
        await _productListCache.Received(1).SetAsync(CacheKey, result.Value, Arg.Any<CancellationToken>());
    }
}
