using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products;

internal static class ProductMappings
{
    public static ProductResponse ToResponse(this Product product) =>
        new(
            product.Id,
            product.Name,
            product.Sku,
            product.Price,
            product.StockQuantity,
            product.CreatedAt,
            product.UpdatedAt);
}
