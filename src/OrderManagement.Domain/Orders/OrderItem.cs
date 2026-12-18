using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Orders;

/// <summary>A product line inside an <see cref="Order"/> with the unit price captured at ordering time.</summary>
public sealed class OrderItem : Entity
{
    private OrderItem(Guid id, Guid productId, int quantity, decimal unitPrice)
        : base(id)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    private OrderItem()
    {
    }

    public Guid ProductId { get; private init; }

    public int Quantity { get; private init; }

    public decimal UnitPrice { get; private init; }

    public decimal LineTotal => Quantity * UnitPrice;

    internal static Result<OrderItem> Create(OrderLine line)
    {
        if (line.Quantity <= 0)
        {
            return OrderErrors.ItemQuantityNotPositive;
        }

        if (line.UnitPrice <= 0)
        {
            return OrderErrors.ItemUnitPriceNotPositive;
        }

        return new OrderItem(Guid.NewGuid(), line.ProductId, line.Quantity, line.UnitPrice);
    }
}
