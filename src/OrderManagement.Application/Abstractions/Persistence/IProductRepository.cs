using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Abstractions.Persistence;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<bool> SkuExistsAsync(string sku, Guid? excludingProductId, CancellationToken cancellationToken);

    Task<PagedResult<Product>> GetPageAsync(string? nameSearch, int page, int pageSize, CancellationToken cancellationToken);

    void Add(Product product);

    void Remove(Product product);
}
