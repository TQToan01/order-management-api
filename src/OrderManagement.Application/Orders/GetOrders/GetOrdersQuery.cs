using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.Orders.GetOrders;

public sealed record GetOrdersQuery(int Page, int PageSize, OrderStatus? Status) : IQuery<PagedResult<OrderResponse>>;
