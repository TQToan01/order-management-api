using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Orders;

public static class OrderErrors
{
    public static readonly Error CustomerNameRequired =
        Error.Validation("Order.CustomerNameRequired", "Customer name is required.");

    public static readonly Error CustomerNameTooLong =
        Error.Validation(
            "Order.CustomerNameTooLong",
            $"Customer name must not exceed {OrderConstraints.CustomerNameMaxLength} characters.");

    public static readonly Error NoItems =
        Error.Validation("Order.NoItems", "An order must contain at least one item.");

    public static readonly Error TooManyItems =
        Error.Validation("Order.TooManyItems", $"An order cannot contain more than {OrderConstraints.MaxItemsPerOrder} items.");

    public static readonly Error DuplicateProduct =
        Error.Validation("Order.DuplicateProduct", "Each product may appear only once per order.");

    public static readonly Error ItemQuantityNotPositive =
        Error.Validation("Order.ItemQuantityNotPositive", "Order item quantity must be greater than zero.");

    public static readonly Error ItemUnitPriceNotPositive =
        Error.Validation("Order.ItemUnitPriceNotPositive", "Order item unit price must be greater than zero.");

    public static Error NotFound(Guid orderId) =>
        Error.NotFound("Order.NotFound", $"Order '{orderId}' was not found.");

    public static Error CannotCancel(OrderStatus status) =>
        Error.Conflict("Order.CannotCancel", $"Only pending orders can be cancelled; this order is {status}.");
}
