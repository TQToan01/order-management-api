using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Products.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : ICommand;
