using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products.GetProductById;

internal sealed class GetProductByIdQueryHandler(IProductRepository products)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(query.Id, cancellationToken);
        return product is null ? ProductErrors.NotFound(query.Id) : product.ToResponse();
    }
}
