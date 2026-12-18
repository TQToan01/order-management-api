using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Common;

namespace OrderManagement.Application.Orders.GetOrders;

internal sealed class GetOrdersQueryHandler(IOrderRepository orders)
    : IQueryHandler<GetOrdersQuery, PagedResult<OrderResponse>>
{
    public async Task<Result<PagedResult<OrderResponse>>> HandleAsync(GetOrdersQuery query, CancellationToken cancellationToken)
    {
        var page = await orders.GetPageAsync(query.Status, query.Page, query.PageSize, cancellationToken);
        return page.Map(order => order.ToResponse());
    }
}
