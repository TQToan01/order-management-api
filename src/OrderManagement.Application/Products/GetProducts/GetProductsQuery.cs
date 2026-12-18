using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Common.Paging;

namespace OrderManagement.Application.Products.GetProducts;

public sealed record GetProductsQuery(int Page, int PageSize, string? Search) : IQuery<PagedResult<ProductResponse>>;
