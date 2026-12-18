using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Orders;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Orders.CancelOrder;

/// <summary>Cancels a pending order and returns its reserved stock in one unit of work.</summary>
internal sealed class CancelOrderCommandHandler(
    IOrderRepository orders,
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IProductListCache productListCache,
    IClock clock)
    : ICommandHandler<CancelOrderCommand, OrderResponse>
{
    public async Task<Result<OrderResponse>> HandleAsync(CancelOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken);
        if (order is null)
        {
            return OrderErrors.NotFound(command.Id);
        }

        var cancelled = order.Cancel();
        if (cancelled.IsFailure)
        {
            return cancelled.Error;
        }

        var restored = await RestoreStockAsync(order, cancellationToken);
        if (restored.IsFailure)
        {
            return restored.Error;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productListCache.InvalidateAsync(cancellationToken);
        return order.ToResponse();
    }

    private async Task<Result> RestoreStockAsync(Order order, CancellationToken cancellationToken)
    {
        var productIds = order.Items.Select(item => item.ProductId).ToList();
        var productsById = (await products.GetByIdsAsync(productIds, cancellationToken)).ToDictionary(product => product.Id);
        var now = clock.UtcNow;

        foreach (var item in order.Items)
        {
            if (!productsById.TryGetValue(item.ProductId, out var product))
            {
                return ProductErrors.NotFound(item.ProductId);
            }

            var increased = product.IncreaseStock(item.Quantity, now);
            if (increased.IsFailure)
            {
                return increased;
            }
        }

        return Result.Success();
    }
}
