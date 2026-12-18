using OrderManagement.Application.Orders.CreateOrder;

namespace OrderManagement.Api.Contracts.Orders;

/// <summary>A new order.</summary>
/// <param name="CustomerName">Name of the ordering customer (max 200 characters).</param>
/// <param name="Items">Between 1 and 100 lines; each product may appear only once.</param>
public sealed record CreateOrderRequest(string CustomerName, IReadOnlyList<CreateOrderItemRequest> Items)
{
    internal CreateOrderCommand ToCommand() =>
        new(CustomerName, Items.Select(item => new CreateOrderItem(item.ProductId, item.Quantity)).ToList());
}

/// <summary>One order line. A value type, so a <c>null</c> entry is rejected during model binding.</summary>
/// <param name="ProductId">Identifier of an existing product.</param>
/// <param name="Quantity">Number of units, greater than zero.</param>
public readonly record struct CreateOrderItemRequest(Guid ProductId, int Quantity);
