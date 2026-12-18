using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Contracts.Orders;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Orders;
using OrderManagement.Application.Orders.CancelOrder;
using OrderManagement.Application.Orders.CreateOrder;
using OrderManagement.Application.Orders.GetOrderById;
using OrderManagement.Application.Orders.GetOrders;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Api.Controllers.V1;

/// <summary>Customer orders.</summary>
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/orders")]
public sealed class OrdersController : ApiController
{
    /// <summary>Places an order, reserving stock and capturing current prices in one transaction.</summary>
    /// <param name="request">Order data.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <response code="404">A referenced product does not exist.</response>
    /// <response code="409">Insufficient stock, or the stock was changed concurrently (retry).</response>
    [HttpPost]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateOrder(
        CreateOrderRequest request,
        [FromServices] ICommandHandler<CreateOrderCommand, OrderResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request.ToCommand(), cancellationToken);
        return ToActionResult(result, order => CreatedAtAction(
            nameof(GetOrderById),
            new { id = order.Id, version = RequestedVersion },
            order));
    }

    /// <summary>Gets an order with its items.</summary>
    /// <param name="id">Order id.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(
        Guid id,
        [FromServices] IQueryHandler<GetOrderByIdQuery, OrderResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetOrderByIdQuery(id), cancellationToken);
        return ToActionResult(result, Ok);
    }

    /// <summary>Lists orders, newest first.</summary>
    /// <param name="handler">Use case handler.</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Items per page (1-100).</param>
    /// <param name="status">Optional status filter: Pending, Confirmed or Cancelled.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [ProducesResponseType<PagedResult<OrderResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrders(
        [FromServices] IQueryHandler<GetOrdersQuery, PagedResult<OrderResponse>> handler,
        [FromQuery] int page = PagingDefaults.FirstPage,
        [FromQuery] int pageSize = PagingDefaults.PageSize,
        [FromQuery] OrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await handler.HandleAsync(new GetOrdersQuery(page, pageSize, status), cancellationToken);
        return ToActionResult(result, Ok);
    }

    /// <summary>Cancels a pending order and returns its items to stock.</summary>
    /// <param name="id">Order id.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <response code="409">The order is not pending, or it was changed concurrently.</response>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelOrder(
        Guid id,
        [FromServices] ICommandHandler<CancelOrderCommand, OrderResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new CancelOrderCommand(id), cancellationToken);
        return ToActionResult(result, Ok);
    }

    private string? RequestedVersion => HttpContext.GetRequestedApiVersion()?.ToString();
}
