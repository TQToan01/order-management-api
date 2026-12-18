using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Orders;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Orders.CreateOrder;

/// <summary>
/// Places an order and reserves stock in one unit of work. Optimistic concurrency on products makes a
/// concurrent reservation of the same stock fail with a conflict instead of overselling.
/// </summary>
internal sealed class CreateOrderCommandHandler(
    IProductRepository products,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IProductListCache productListCache,
    IClock clock)
    : ICommandHandler<CreateOrderCommand, OrderResponse>
{
    public async Task<Result<OrderResponse>> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var productIds = command.Items.Select(item => item.ProductId).ToList();
        var productsById = (await products.GetByIdsAsync(productIds, cancellationToken)).ToDictionary(product => product.Id);

        var missingProductId = productIds.Find(id => !productsById.ContainsKey(id));
        if (missingProductId != Guid.Empty)
        {
            return ProductErrors.NotFound(missingProductId);
        }

        var now = clock.UtcNow;
        var lines = command.Items
            .Select(item => new OrderLine(item.ProductId, item.Quantity, productsById[item.ProductId].Price))
            .ToList();

        var order = Order.Create(command.CustomerName, lines, now);
        if (order.IsFailure)
        {
            return order.Error;
        }

        var reserved = ReserveStock(order.Value, productsById, now);
        if (reserved.IsFailure)
        {
            return reserved.Error;
        }

        orders.Add(order.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productListCache.InvalidateAsync(cancellationToken);
        return order.Value.ToResponse();
    }

    private static Result ReserveStock(Order order, Dictionary<Guid, Product> productsById, DateTimeOffset now)
    {
        foreach (var item in order.Items)
        {
            var decreased = productsById[item.ProductId].DecreaseStock(item.Quantity, now);
            if (decreased.IsFailure)
            {
                return decreased;
            }
        }

        return Result.Success();
    }
}
