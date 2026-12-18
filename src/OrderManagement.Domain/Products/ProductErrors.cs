using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Products;

public static class ProductErrors
{
    public static readonly Error NameRequired =
        Error.Validation("Product.NameRequired", "Product name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("Product.NameTooLong", $"Product name must not exceed {ProductConstraints.NameMaxLength} characters.");

    public static readonly Error SkuRequired =
        Error.Validation("Product.SkuRequired", "Product SKU is required.");

    public static readonly Error SkuTooLong =
        Error.Validation("Product.SkuTooLong", $"Product SKU must not exceed {ProductConstraints.SkuMaxLength} characters.");

    public static readonly Error PriceNotPositive =
        Error.Validation("Product.PriceNotPositive", "Product price must be greater than zero.");

    public static readonly Error StockNegative =
        Error.Validation("Product.StockNegative", "Product stock quantity cannot be negative.");

    public static readonly Error QuantityNotPositive =
        Error.Validation("Product.QuantityNotPositive", "Stock adjustment quantity must be greater than zero.");

    public static Error InsufficientStock(Guid productId, int available, int requested) =>
        Error.Conflict(
            "Product.InsufficientStock",
            $"Product '{productId}' has {available} item(s) in stock but {requested} were requested.");

    public static Error NotFound(Guid productId) =>
        Error.NotFound("Product.NotFound", $"Product '{productId}' was not found.");

    public static Error SkuAlreadyExists(string sku) =>
        Error.Conflict("Product.SkuAlreadyExists", $"A product with SKU '{sku}' already exists.");

    public static Error InUse(Guid productId) =>
        Error.Conflict("Product.InUse", $"Product '{productId}' is referenced by existing orders and cannot be deleted.");
}
