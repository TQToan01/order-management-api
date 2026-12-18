using Microsoft.Extensions.Options;
using OrderManagement.Application.Abstractions.Caching;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Application.Products.GetProducts;

namespace OrderManagement.Application.UnitTests.Products;

public sealed class ProductListCacheTests
{
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly ProductListCache _productListCache;

    public ProductListCacheTests()
    {
        _productListCache = new ProductListCache(_cache, Options.Create(new CacheOptions()));
    }

    [Fact]
    public async Task GetKeyAsync_EmbedsCurrentVersionAndQuery()
    {
        _cache.GetAsync<string>(ProductListCache.VersionKey, Arg.Any<CancellationToken>()).Returns("v42");

        var key = await _productListCache.GetKeyAsync(new GetProductsQuery(2, 10, " Mouse "), CancellationToken.None);

        key.Should().Be("products:list:v42:page=2:size=10:search=MOUSE");
    }

    [Fact]
    public async Task InvalidateAsync_RotatesVersionSoNewKeysDiffer()
    {
        await _productListCache.InvalidateAsync(CancellationToken.None);

        await _cache.Received(1).SetAsync(
            ProductListCache.VersionKey,
            Arg.Is<string>(version => !string.IsNullOrWhiteSpace(version)),
            Arg.Any<TimeSpan>(),
            Arg.Any<CancellationToken>());
    }
}
