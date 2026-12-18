using FluentValidation.TestHelper;
using OrderManagement.Application.Orders.CreateOrder;
using OrderManagement.Application.Orders.GetOrders;
using OrderManagement.Application.Products.CreateProduct;
using OrderManagement.Application.Products.GetProducts;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.UnitTests.Validation;

public sealed class ValidatorTests
{
    [Fact]
    public void CreateProduct_WithValidInput_Passes()
    {
        var result = new CreateProductCommandValidator().TestValidate(new CreateProductCommand("Keyboard", "KB-1", 9.99m, 0));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("", "KB-1", 1, 0, nameof(CreateProductCommand.Name))]
    [InlineData("Keyboard", "", 1, 0, nameof(CreateProductCommand.Sku))]
    [InlineData("Keyboard", "KB 1", 1, 0, nameof(CreateProductCommand.Sku))]
    [InlineData("Keyboard", "KB-1", 0, 0, nameof(CreateProductCommand.Price))]
    [InlineData("Keyboard", "KB-1", 1.999, 0, nameof(CreateProductCommand.Price))]
    [InlineData("Keyboard", "KB-1", 1, -1, nameof(CreateProductCommand.StockQuantity))]
    public void CreateProduct_WithInvalidInput_Fails(string name, string sku, decimal price, int stock, string property)
    {
        var result = new CreateProductCommandValidator().TestValidate(new CreateProductCommand(name, sku, price, stock));

        result.ShouldHaveValidationErrorFor(property);
    }

    [Fact]
    public void CreateOrder_WithoutItems_Fails()
    {
        var result = new CreateOrderCommandValidator().TestValidate(new CreateOrderCommand("Alice", []));

        result.ShouldHaveValidationErrorFor(command => command.Items);
    }

    [Fact]
    public void CreateOrder_WithNullItems_FailsWithoutThrowing()
    {
        var result = new CreateOrderCommandValidator().TestValidate(new CreateOrderCommand("Alice", null!));

        result.ShouldHaveValidationErrorFor(command => command.Items);
    }

    [Fact]
    public void CreateOrder_WithDuplicateProducts_Fails()
    {
        var productId = Guid.NewGuid();

        var result = new CreateOrderCommandValidator()
            .TestValidate(new CreateOrderCommand("Alice", [new(productId, 1), new(productId, 2)]));

        result.ShouldHaveValidationErrorFor(command => command.Items);
    }

    [Fact]
    public void CreateOrder_WithInvalidItem_Fails()
    {
        var result = new CreateOrderCommandValidator()
            .TestValidate(new CreateOrderCommand(" ", [new(Guid.Empty, 0)]));

        result.ShouldHaveValidationErrorFor(command => command.CustomerName);
        result.ShouldHaveValidationErrorFor("Items[0].ProductId");
        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void GetProducts_WithInvalidPaging_Fails(int page, int pageSize)
    {
        var result = new GetProductsQueryValidator().TestValidate(new GetProductsQuery(page, pageSize, null));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void GetOrders_WithUndefinedStatus_Fails()
    {
        var result = new GetOrdersQueryValidator().TestValidate(new GetOrdersQuery(1, 20, (OrderStatus)99));

        result.ShouldHaveValidationErrorFor(query => query.Status);
    }
}
