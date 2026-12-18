using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Products.CreateProduct;

public sealed record CreateProductCommand(string Name, string Sku, decimal Price, int StockQuantity)
    : ICommand<ProductResponse>;
