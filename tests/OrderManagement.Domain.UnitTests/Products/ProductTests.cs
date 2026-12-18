using OrderManagement.Domain.Products;

namespace OrderManagement.Domain.UnitTests.Products;

public sealed class ProductTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Later = CreatedAt.AddHours(1);

    [Fact]
    public void Create_WithValidData_NormalizesAndSetsTimestamps()
    {
        var result = Product.Create("  Keyboard ", " kb-001 ", 49.99m, 10, CreatedAt);

        result.IsSuccess.Should().BeTrue();
        var product = result.Value;
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be("Keyboard");
        product.Sku.Should().Be("KB-001");
        product.Price.Should().Be(49.99m);
        product.StockQuantity.Should().Be(10);
        product.CreatedAt.Should().Be(CreatedAt);
        product.UpdatedAt.Should().Be(CreatedAt);
    }

    [Theory]
    [InlineData("", "SKU", 1, 0, "Product.NameRequired")]
    [InlineData("Name", " ", 1, 0, "Product.SkuRequired")]
    [InlineData("Name", "SKU", 0, 0, "Product.PriceNotPositive")]
    [InlineData("Name", "SKU", -5, 0, "Product.PriceNotPositive")]
    [InlineData("Name", "SKU", 1, -1, "Product.StockNegative")]
    public void Create_WithInvalidData_Fails(string name, string sku, decimal price, int stock, string expectedCode)
    {
        var result = Product.Create(name, sku, price, stock, CreatedAt);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Create_WithTooLongName_Fails()
    {
        var name = new string('a', ProductConstraints.NameMaxLength + 1);

        var result = Product.Create(name, "SKU", 1m, 0, CreatedAt);

        result.Error.Should().Be(ProductErrors.NameTooLong);
    }

    [Fact]
    public void DecreaseStock_WithinAvailableStock_ReducesStock()
    {
        var product = CreateProduct(stock: 5);

        var result = product.DecreaseStock(3, Later);

        result.IsSuccess.Should().BeTrue();
        product.StockQuantity.Should().Be(2);
        product.UpdatedAt.Should().Be(Later);
    }

    [Fact]
    public void DecreaseStock_BeyondAvailableStock_FailsAndKeepsStock()
    {
        var product = CreateProduct(stock: 2);

        var result = product.DecreaseStock(3, Later);

        result.Error.Code.Should().Be("Product.InsufficientStock");
        product.StockQuantity.Should().Be(2);
        product.UpdatedAt.Should().Be(CreatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void StockAdjustments_WithNonPositiveQuantity_Fail(int quantity)
    {
        var product = CreateProduct(stock: 2);

        product.DecreaseStock(quantity, Later).Error.Should().Be(ProductErrors.QuantityNotPositive);
        product.IncreaseStock(quantity, Later).Error.Should().Be(ProductErrors.QuantityNotPositive);
        product.StockQuantity.Should().Be(2);
    }

    [Fact]
    public void IncreaseStock_AddsToStock()
    {
        var product = CreateProduct(stock: 2);

        product.IncreaseStock(4, Later);

        product.StockQuantity.Should().Be(6);
        product.UpdatedAt.Should().Be(Later);
    }

    [Fact]
    public void UpdateDetails_WithValidData_ReplacesDetails()
    {
        var product = CreateProduct(stock: 2);

        var result = product.UpdateDetails("Mouse", "ms-1", 19.5m, 7, Later);

        result.IsSuccess.Should().BeTrue();
        product.Name.Should().Be("Mouse");
        product.Sku.Should().Be("MS-1");
        product.Price.Should().Be(19.5m);
        product.StockQuantity.Should().Be(7);
        product.UpdatedAt.Should().Be(Later);
    }

    [Fact]
    public void UpdateDetails_WithInvalidData_LeavesProductUnchanged()
    {
        var product = CreateProduct(stock: 2);

        var result = product.UpdateDetails("Mouse", "MS-1", 0m, 7, Later);

        result.Error.Should().Be(ProductErrors.PriceNotPositive);
        product.Name.Should().Be("Keyboard");
        product.StockQuantity.Should().Be(2);
    }

    private static Product CreateProduct(int stock) =>
        Product.Create("Keyboard", "KB-001", 49.99m, stock, CreatedAt).Value;
}
