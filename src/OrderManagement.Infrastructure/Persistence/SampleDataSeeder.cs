using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Domain.Products;

namespace OrderManagement.Infrastructure.Persistence;

internal sealed partial class SampleDataSeeder(
    OrderManagementDbContext dbContext,
    IClock clock,
    ILogger<SampleDataSeeder> logger)
{
    private static readonly (string Name, string Sku, decimal Price, int Stock)[] SampleProducts =
    [
        ("Mechanical Keyboard", "KB-MECH-001", 89.90m, 50),
        ("Wireless Mouse", "MS-WL-001", 29.90m, 120),
        ("27-inch 4K Monitor", "MN-27-4K-001", 349.00m, 15),
        ("USB-C Docking Station", "DK-USBC-001", 159.00m, 30),
    ];

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await dbContext.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = clock.UtcNow;
        var products = SampleProducts
            .Select(sample => Product.Create(sample.Name, sample.Sku, sample.Price, sample.Stock, now).Value)
            .ToList();

        dbContext.Products.AddRange(products);
        await dbContext.SaveChangesAsync(cancellationToken);
        LogSeeded(logger, products.Count);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded {ProductCount} sample products")]
    private static partial void LogSeeded(ILogger logger, int productCount);
}
