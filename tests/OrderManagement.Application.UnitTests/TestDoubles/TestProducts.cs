using OrderManagement.Domain.Products;

namespace OrderManagement.Application.UnitTests.TestDoubles;

internal static class TestProducts
{
    public static Product Create(string sku = "SKU-1", decimal price = 10m, int stock = 10) =>
        Product.Create($"Product {sku}", sku, price, stock, FixedClock.Now).Value;
}
