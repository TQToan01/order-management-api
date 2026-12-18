using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Products;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository(OrderManagementDbContext dbContext) : IProductRepository
{
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await dbContext.Products.Where(product => ids.Contains(product.Id)).ToListAsync(cancellationToken);

    public Task<bool> SkuExistsAsync(string sku, Guid? excludingProductId, CancellationToken cancellationToken) =>
        dbContext.Products.AnyAsync(
            product => product.Sku == sku && (excludingProductId == null || product.Id != excludingProductId),
            cancellationToken);

    public Task<PagedResult<Product>> GetPageAsync(
        string? nameSearch,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(nameSearch))
        {
            var pattern = nameSearch.ToContainsPattern();
            query = query.Where(product => EF.Functions.ILike(product.Name, pattern, QueryableExtensions.LikeEscapeCharacter));
        }

        return query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    public void Add(Product product) => dbContext.Products.Add(product);

    public void Remove(Product product) => dbContext.Products.Remove(product);
}
