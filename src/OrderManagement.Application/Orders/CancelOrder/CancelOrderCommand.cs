using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Orders.CancelOrder;

public sealed record CancelOrderCommand(Guid Id) : ICommand<OrderResponse>;
