using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products.CreateProduct;

internal sealed class CreateProductCommandHandler(
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IProductListCache productListCache,
    IClock clock)
    : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var sku = Product.NormalizeSku(command.Sku);
        if (await products.SkuExistsAsync(sku, excludingProductId: null, cancellationToken))
        {
            return ProductErrors.SkuAlreadyExists(sku);
        }

        var created = Product.Create(command.Name, sku, command.Price, command.StockQuantity, clock.UtcNow);
        if (created.IsFailure)
        {
            return created.Error;
        }

        products.Add(created.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productListCache.InvalidateAsync(cancellationToken);
        return created.Value.ToResponse();
    }
}
