using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Orders;

/// <summary>Aggregate root for a customer order; owns its items and guards status transitions.</summary>
public sealed class Order : Entity
{
    private readonly List<OrderItem> _items = [];

    private Order(Guid id, string customerName, DateTimeOffset utcNow)
        : base(id)
    {
        CustomerName = customerName;
        Status = OrderStatus.Pending;
        CreatedAt = utcNow;
    }

    private Order()
    {
    }

    public string CustomerName { get; private init; } = string.Empty;

    public OrderStatus Status { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTimeOffset CreatedAt { get; private init; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Result<Order> Create(string customerName, IReadOnlyCollection<OrderLine> lines, DateTimeOffset utcNow)
    {
        var validation = Validate(customerName, lines);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var order = new Order(Guid.NewGuid(), customerName.Trim(), utcNow);
        foreach (var line in lines)
        {
            var item = OrderItem.Create(line);
            if (item.IsFailure)
            {
                return item.Error;
            }

            order._items.Add(item.Value);
        }

        order.TotalAmount = order._items.Sum(item => item.LineTotal);
        return order;
    }

    public Result Cancel()
    {
        if (Status != OrderStatus.Pending)
        {
            return OrderErrors.CannotCancel(Status);
        }

        Status = OrderStatus.Cancelled;
        return Result.Success();
    }

    private static Result Validate(string customerName, IReadOnlyCollection<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            return OrderErrors.CustomerNameRequired;
        }

        if (customerName.Trim().Length > OrderConstraints.CustomerNameMaxLength)
        {
            return OrderErrors.CustomerNameTooLong;
        }

        if (lines.Count == 0)
        {
            return OrderErrors.NoItems;
        }

        if (lines.Count > OrderConstraints.MaxItemsPerOrder)
        {
            return OrderErrors.TooManyItems;
        }

        var hasDuplicates = lines.Select(line => line.ProductId).Distinct().Count() != lines.Count;
        return hasDuplicates ? OrderErrors.DuplicateProduct : Result.Success();
    }
}
