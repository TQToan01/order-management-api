using OrderManagement.Application.Products.CreateProduct;
using OrderManagement.Application.Products.UpdateProduct;

namespace OrderManagement.Api.Contracts.Products;

/// <summary>Data for a new product.</summary>
/// <param name="Name">Display name (max 200 characters).</param>
/// <param name="Sku">Unique stock keeping unit; letters, digits, '.', '_' and '-' (stored upper-case).</param>
/// <param name="Price">Unit price, greater than zero with at most two decimals.</param>
/// <param name="StockQuantity">Units in stock, zero or more.</param>
public sealed record CreateProductRequest(string Name, string Sku, decimal Price, int StockQuantity)
{
    internal CreateProductCommand ToCommand() => new(Name, Sku, Price, StockQuantity);
}

/// <summary>Replacement data for an existing product.</summary>
/// <param name="Name">Display name (max 200 characters).</param>
/// <param name="Sku">Unique stock keeping unit; letters, digits, '.', '_' and '-' (stored upper-case).</param>
/// <param name="Price">Unit price, greater than zero with at most two decimals.</param>
/// <param name="StockQuantity">Units in stock, zero or more.</param>
public sealed record UpdateProductRequest(string Name, string Sku, decimal Price, int StockQuantity)
{
    internal UpdateProductCommand ToCommand(Guid id) => new(id, Name, Sku, Price, StockQuantity);
}
