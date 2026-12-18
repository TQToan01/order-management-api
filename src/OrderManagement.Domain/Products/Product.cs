using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Products;

/// <summary>A sellable item with a unique SKU, a positive price and a non-negative stock level.</summary>
public sealed class Product : Entity
{
    private Product(Guid id, string name, string sku, decimal price, int stockQuantity, DateTimeOffset utcNow)
        : base(id)
    {
        Name = name;
        Sku = sku;
        Price = price;
        StockQuantity = stockQuantity;
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    private Product()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Sku { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public DateTimeOffset CreatedAt { get; private init; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static Result<Product> Create(string name, string sku, decimal price, int stockQuantity, DateTimeOffset utcNow)
    {
        var validation = ValidateDetails(name, sku, price, stockQuantity);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        return new Product(Guid.NewGuid(), name.Trim(), NormalizeSku(sku), price, stockQuantity, utcNow);
    }

    /// <summary>Canonical SKU form (trimmed, upper-case) so uniqueness is case-insensitive.</summary>
    public static string NormalizeSku(string sku) => sku.Trim().ToUpperInvariant();

    public Result UpdateDetails(string name, string sku, decimal price, int stockQuantity, DateTimeOffset utcNow)
    {
        var validation = ValidateDetails(name, sku, price, stockQuantity);
        if (validation.IsFailure)
        {
            return validation;
        }

        Name = name.Trim();
        Sku = NormalizeSku(sku);
        Price = price;
        StockQuantity = stockQuantity;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result DecreaseStock(int quantity, DateTimeOffset utcNow)
    {
        if (quantity <= 0)
        {
            return ProductErrors.QuantityNotPositive;
        }

        if (quantity > StockQuantity)
        {
            return ProductErrors.InsufficientStock(Id, StockQuantity, quantity);
        }

        StockQuantity -= quantity;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    public Result IncreaseStock(int quantity, DateTimeOffset utcNow)
    {
        if (quantity <= 0)
        {
            return ProductErrors.QuantityNotPositive;
        }

        StockQuantity += quantity;
        UpdatedAt = utcNow;
        return Result.Success();
    }

    private static Result ValidateDetails(string name, string sku, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.NameRequired;
        }

        if (name.Trim().Length > ProductConstraints.NameMaxLength)
        {
            return ProductErrors.NameTooLong;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return ProductErrors.SkuRequired;
        }

        if (sku.Trim().Length > ProductConstraints.SkuMaxLength)
        {
            return ProductErrors.SkuTooLong;
        }

        if (price <= 0)
        {
            return ProductErrors.PriceNotPositive;
        }

        return stockQuantity < 0 ? ProductErrors.StockNegative : Result.Success();
    }
}
