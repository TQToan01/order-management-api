using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(OrderManagementDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Orders.Include(order => order.Items).FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public Task<PagedResult<Order>> GetPageAsync(
        OrderStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Orders.AsNoTracking();
        if (status is not null)
        {
            query = query.Where(order => order.Status == status);
        }

        return query
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ThenBy(order => order.Id)
            .AsSplitQuery()
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    public Task<bool> AnyContainsProductAsync(Guid productId, CancellationToken cancellationToken) =>
        dbContext.Set<OrderItem>().AnyAsync(item => item.ProductId == productId, cancellationToken);

    public void Add(Order order) => dbContext.Orders.Add(order);
}
