using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Orders.CancelOrder;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Application.UnitTests.TestDoubles;
using OrderManagement.Domain.Orders;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.UnitTests.Orders;

public sealed class CancelOrderCommandHandlerTests
{
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IProductListCache _productListCache = Substitute.For<IProductListCache>();
    private readonly CancelOrderCommandHandler _handler;

    public CancelOrderCommandHandlerTests()
    {
        _handler = new CancelOrderCommandHandler(_orders, _products, _unitOfWork, _productListCache, new FixedClock());
    }

    [Fact]
    public async Task HandleAsync_WhenPending_CancelsAndRestoresStock()
    {
        var product = TestProducts.Create(stock: 4);
        var order = GivenOrder(product, quantity: 3);

        var result = await _handler.HandleAsync(new CancelOrderCommand(order.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(nameof(OrderStatus.Cancelled));
        product.StockQuantity.Should().Be(7);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _productListCache.Received(1).InvalidateAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenNotPending_FailsWithoutRestoringStock()
    {
        var product = TestProducts.Create(stock: 4);
        var order = GivenOrder(product, quantity: 3);
        order.Cancel();

        var result = await _handler.HandleAsync(new CancelOrderCommand(order.Id), CancellationToken.None);

        result.Error.Code.Should().Be("Order.CannotCancel");
        product.StockQuantity.Should().Be(4);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task HandleAsync_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();

        var result = await _handler.HandleAsync(new CancelOrderCommand(orderId), CancellationToken.None);

        result.Error.Should().Be(OrderErrors.NotFound(orderId));
    }

    private Order GivenOrder(Product product, int quantity)
    {
        var order = Order.Create("Alice", [new OrderLine(product.Id, quantity, product.Price)], FixedClock.Now).Value;
        _orders.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        _products.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>()).Returns([product]);
        return order;
    }
}
