using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Application.Products.CreateProduct;
using OrderManagement.Application.Products.DeleteProduct;
using OrderManagement.Application.Products.UpdateProduct;
using OrderManagement.Application.UnitTests.TestDoubles;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.UnitTests.Products;

public sealed class ProductCommandHandlerTests
{
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IProductListCache _productListCache = Substitute.For<IProductListCache>();
    private readonly FixedClock _clock = new();

    [Fact]
    public async Task Create_WithUniqueSku_SavesAndInvalidatesCache()
    {
        var handler = new CreateProductCommandHandler(_products, _unitOfWork, _productListCache, _clock);

        var result = await handler.HandleAsync(new CreateProductCommand("Keyboard", "kb-1", 49.99m, 5), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sku.Should().Be("KB-1");
        _products.Received(1).Add(Arg.Is<Product>(product => product.Sku == "KB-1"));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _productListCache.Received(1).InvalidateAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_WithExistingSku_ReturnsConflict()
    {
        _products.SkuExistsAsync("KB-1", null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateProductCommandHandler(_products, _unitOfWork, _productListCache, _clock);

        var result = await handler.HandleAsync(new CreateProductCommand("Keyboard", "kb-1", 49.99m, 5), CancellationToken.None);

        result.Error.Should().Be(ProductErrors.SkuAlreadyExists("KB-1"));
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        await _productListCache.DidNotReceiveWithAnyArgs().InvalidateAsync(default);
    }

    [Fact]
    public async Task Update_WhenProductExists_UpdatesAndInvalidatesCache()
    {
        var product = TestProducts.Create("KB-1");
        _products.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        var handler = new UpdateProductCommandHandler(_products, _unitOfWork, _productListCache, _clock);

        var result = await handler.HandleAsync(
            new UpdateProductCommand(product.Id, "Keyboard v2", "KB-1", 59m, 8),
            CancellationToken.None);

        result.Value.Name.Should().Be("Keyboard v2");
        product.Price.Should().Be(59m);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _productListCache.Received(1).InvalidateAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_WhenProductMissing_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        var handler = new UpdateProductCommandHandler(_products, _unitOfWork, _productListCache, _clock);

        var result = await handler.HandleAsync(new UpdateProductCommand(id, "Name", "SKU", 1m, 1), CancellationToken.None);

        result.Error.Should().Be(ProductErrors.NotFound(id));
    }

    [Fact]
    public async Task Delete_WhenUnused_RemovesAndInvalidatesCache()
    {
        var product = TestProducts.Create();
        _products.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        var handler = new DeleteProductCommandHandler(_products, _orders, _unitOfWork, _productListCache);

        var result = await handler.HandleAsync(new DeleteProductCommand(product.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _products.Received(1).Remove(product);
        await _productListCache.Received(1).InvalidateAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_WhenReferencedByOrders_ReturnsConflict()
    {
        var product = TestProducts.Create();
        _products.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        _orders.AnyContainsProductAsync(product.Id, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new DeleteProductCommandHandler(_products, _orders, _unitOfWork, _productListCache);

        var result = await handler.HandleAsync(new DeleteProductCommand(product.Id), CancellationToken.None);

        result.Error.Should().Be(ProductErrors.InUse(product.Id));
        _products.DidNotReceiveWithAnyArgs().Remove(default!);
    }
}
