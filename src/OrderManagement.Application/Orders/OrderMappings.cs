using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.Orders;

internal static class OrderMappings
{
    public static OrderResponse ToResponse(this Order order) =>
        new(
            order.Id,
            order.CustomerName,
            order.Status.ToString(),
            order.TotalAmount,
            order.CreatedAt,
            order.Items.Select(ToResponse).ToList());

    private static OrderItemResponse ToResponse(OrderItem item) =>
        new(item.Id, item.ProductId, item.Quantity, item.UnitPrice, item.LineTotal);
}
