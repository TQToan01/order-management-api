using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Orders.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IQuery<OrderResponse>;
