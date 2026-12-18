using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Products.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;
