namespace OrderManagement.Application.Orders;

public sealed record OrderResponse(
    Guid Id,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemResponse> Items);

public sealed record OrderItemResponse(Guid Id, Guid ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);
