using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Orders.CreateOrder;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Application.UnitTests.TestDoubles;
using OrderManagement.Domain.Orders;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.UnitTests.Orders;

public sealed class CreateOrderCommandHandlerTests
{
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IProductListCache _productListCache = Substitute.For<IProductListCache>();
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _handler = new CreateOrderCommandHandler(_products, _orders, _unitOfWork, _productListCache, new FixedClock());
    }

    [Fact]
    public async Task HandleAsync_WithAvailableStock_CreatesOrderAndDeductsStock()
    {
        var keyboard = TestProducts.Create("KB", price: 50m, stock: 5);
        var mouse = TestProducts.Create("MS", price: 20m, stock: 3);
        GivenProducts(keyboard, mouse);
        var command = new CreateOrderCommand("Alice", [new(keyboard.Id, 2), new(mouse.Id, 3)]);

        var result = await _handler.HandleAsync(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(160m);
        result.Value.Status.Should().Be(nameof(OrderStatus.Pending));
        result.Value.Items.Should().ContainSingle(item => item.ProductId == keyboard.Id && item.UnitPrice == 50m);
        keyboard.StockQuantity.Should().Be(3);
        mouse.StockQuantity.Should().Be(0);
        _orders.Received(1).Add(Arg.Is<Order>(order => order.Id == result.Value.Id));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _productListCache.Received(1).InvalidateAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenStockIsInsufficient_FailsWithoutSaving()
    {
        var keyboard = TestProducts.Create("KB", stock: 1);
        GivenProducts(keyboard);
        var command = new CreateOrderCommand("Alice", [new(keyboard.Id, 2)]);

        var result = await _handler.HandleAsync(command, CancellationToken.None);

        result.Error.Code.Should().Be("Product.InsufficientStock");
        _orders.DidNotReceiveWithAnyArgs().Add(default!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
        await _productListCache.DidNotReceiveWithAnyArgs().InvalidateAsync(default);
    }

    [Fact]
    public async Task HandleAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var keyboard = TestProducts.Create("KB");
        var missingProductId = Guid.NewGuid();
        GivenProducts(keyboard);
        var command = new CreateOrderCommand("Alice", [new(keyboard.Id, 1), new(missingProductId, 1)]);

        var result = await _handler.HandleAsync(command, CancellationToken.None);

        result.Error.Should().Be(ProductErrors.NotFound(missingProductId));
        keyboard.StockQuantity.Should().Be(10);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    private void GivenProducts(params Product[] products) =>
        _products.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(products);
}
