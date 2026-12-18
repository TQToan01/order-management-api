using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<Order>> GetPageAsync(OrderStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    Task<bool> AnyContainsProductAsync(Guid productId, CancellationToken cancellationToken);

    void Add(Order order);
}
