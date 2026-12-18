using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Products.Caching;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products.DeleteProduct;

internal sealed class DeleteProductCommandHandler(
    IProductRepository products,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IProductListCache productListCache)
    : ICommandHandler<DeleteProductCommand>
{
    public async Task<Result> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        if (await orders.AnyContainsProductAsync(product.Id, cancellationToken))
        {
            return ProductErrors.InUse(product.Id);
        }

        products.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productListCache.InvalidateAsync(cancellationToken);
        return Result.Success();
    }
}
