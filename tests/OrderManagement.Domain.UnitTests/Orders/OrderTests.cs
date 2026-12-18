using OrderManagement.Domain.Orders;

namespace OrderManagement.Domain.UnitTests.Orders;

public sealed class OrderTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_WithValidLines_ComputesTotalAndStartsPending()
    {
        OrderLine[] lines =
        [
            new(Guid.NewGuid(), 2, 10.50m),
            new(Guid.NewGuid(), 3, 4.25m),
        ];

        var result = Order.Create(" Alice ", lines, Now);

        result.IsSuccess.Should().BeTrue();
        var order = result.Value;
        order.CustomerName.Should().Be("Alice");
        order.Status.Should().Be(OrderStatus.Pending);
        order.CreatedAt.Should().Be(Now);
        order.TotalAmount.Should().Be(33.75m);
        order.Items.Should().HaveCount(2);
        order.Items.Should().ContainSingle(item => item.ProductId == lines[0].ProductId && item.UnitPrice == 10.50m);
    }

    [Fact]
    public void Create_WithoutLines_Fails()
    {
        var result = Order.Create("Alice", [], Now);

        result.Error.Should().Be(OrderErrors.NoItems);
    }

    [Fact]
    public void Create_WithBlankCustomer_Fails()
    {
        var result = Order.Create(" ", [new OrderLine(Guid.NewGuid(), 1, 1m)], Now);

        result.Error.Should().Be(OrderErrors.CustomerNameRequired);
    }

    [Fact]
    public void Create_WithDuplicateProduct_Fails()
    {
        var productId = Guid.NewGuid();

        var result = Order.Create("Alice", [new OrderLine(productId, 1, 1m), new OrderLine(productId, 2, 1m)], Now);

        result.Error.Should().Be(OrderErrors.DuplicateProduct);
    }

    [Theory]
    [InlineData(0, 1, "Order.ItemQuantityNotPositive")]
    [InlineData(1, 0, "Order.ItemUnitPriceNotPositive")]
    public void Create_WithInvalidLine_Fails(int quantity, decimal unitPrice, string expectedCode)
    {
        var result = Order.Create("Alice", [new OrderLine(Guid.NewGuid(), quantity, unitPrice)], Now);

        result.Error.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Cancel_WhenPending_MarksCancelled()
    {
        var order = CreateOrder();

        var result = order.Cancel();

        result.IsSuccess.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_Fails()
    {
        var order = CreateOrder();
        order.Cancel();

        var result = order.Cancel();

        result.Error.Code.Should().Be("Order.CannotCancel");
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    private static Order CreateOrder() =>
        Order.Create("Alice", [new OrderLine(Guid.NewGuid(), 1, 5m)], Now).Value;
}
