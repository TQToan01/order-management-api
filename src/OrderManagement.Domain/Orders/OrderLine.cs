namespace OrderManagement.Domain.Orders;

/// <summary>Input for one line of a new order; <see cref="UnitPrice"/> is the product price at ordering time.</summary>
public sealed record OrderLine(Guid ProductId, int Quantity, decimal UnitPrice);
