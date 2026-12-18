using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Products.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, string Name, string Sku, decimal Price, int StockQuantity)
    : ICommand<ProductResponse>;
