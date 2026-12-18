using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products.UpdateProduct;

internal sealed class UpdateProductCommandHandler(
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IProductListCache productListCache,
    IClock clock)
    : ICommandHandler<UpdateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        var sku = Product.NormalizeSku(command.Sku);
        if (await products.SkuExistsAsync(sku, excludingProductId: product.Id, cancellationToken))
        {
            return ProductErrors.SkuAlreadyExists(sku);
        }

        var updated = product.UpdateDetails(command.Name, sku, command.Price, command.StockQuantity, clock.UtcNow);
        if (updated.IsFailure)
        {
            return updated.Error;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productListCache.InvalidateAsync(cancellationToken);
        return product.ToResponse();
    }
}
