using OrderManagement.Application.Abstractions.Messaging;

namespace OrderManagement.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(string CustomerName, IReadOnlyList<CreateOrderItem> Items) : ICommand<OrderResponse>;

public sealed record CreateOrderItem(Guid ProductId, int Quantity);
