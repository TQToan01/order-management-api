using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Contracts.Products;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Products;
using OrderManagement.Application.Products.CreateProduct;
using OrderManagement.Application.Products.DeleteProduct;
using OrderManagement.Application.Products.GetProductById;
using OrderManagement.Application.Products.GetProducts;
using OrderManagement.Application.Products.UpdateProduct;

namespace OrderManagement.Api.Controllers.V1;

/// <summary>Product catalogue and stock levels.</summary>
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsController : ApiController
{
    /// <summary>Lists products ordered by name (cached briefly).</summary>
    /// <param name="handler">Use case handler.</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Items per page (1-100).</param>
    /// <param name="search">Optional case-insensitive filter on the product name.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [ProducesResponseType<PagedResult<ProductResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetProducts(
        [FromServices] IQueryHandler<GetProductsQuery, PagedResult<ProductResponse>> handler,
        [FromQuery] int page = PagingDefaults.FirstPage,
        [FromQuery] int pageSize = PagingDefaults.PageSize,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await handler.HandleAsync(new GetProductsQuery(page, pageSize, search), cancellationToken);
        return ToActionResult(result, Ok);
    }

    /// <summary>Gets a product by id.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(
        Guid id,
        [FromServices] IQueryHandler<GetProductByIdQuery, ProductResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return ToActionResult(result, Ok);
    }

    /// <summary>Creates a product. The SKU must be unique.</summary>
    /// <param name="request">Product data.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProduct(
        CreateProductRequest request,
        [FromServices] ICommandHandler<CreateProductCommand, ProductResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request.ToCommand(), cancellationToken);
        return ToActionResult(result, product => CreatedAtAction(
            nameof(GetProductById),
            new { id = product.Id, version = RequestedVersion },
            product));
    }

    /// <summary>Replaces the details of a product.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="request">New product data.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProduct(
        Guid id,
        UpdateProductRequest request,
        [FromServices] ICommandHandler<UpdateProductCommand, ProductResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request.ToCommand(id), cancellationToken);
        return ToActionResult(result, Ok);
    }

    /// <summary>Deletes a product that is not referenced by any order.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="handler">Use case handler.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteProduct(
        Guid id,
        [FromServices] ICommandHandler<DeleteProductCommand> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new DeleteProductCommand(id), cancellationToken);
        return ToActionResult(result, NoContent);
    }

    private string? RequestedVersion => HttpContext.GetRequestedApiVersion()?.ToString();
}
