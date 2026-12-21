using System.Net;
using System.Net.Http.Json;
using OrderManagement.Api.IntegrationTests.Infrastructure;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Application.Orders;
using OrderManagement.Application.Products;

namespace OrderManagement.Api.IntegrationTests;

[Trait("Category", "Integration")]
[Collection(ApiCollection.Name)]
public sealed class OrderLifecycleTests(ApiFactory factory)
{
    private const string ProductsUrl = "/api/v1/products";
    private const string OrdersUrl = "/api/v1/orders";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateProduct_CreateOrder_GetOrder_Cancel_RestoresStock()
    {
        var product = await CreateProductAsync(price: 25.50m, stock: 10);

        var createOrder = await _client.PostAsJsonAsync(OrdersUrl, new
        {
            customerName = "Alice",
            items = new[] { new { productId = product.Id, quantity = 4 } },
        });
        var order = await createOrder.ShouldHaveStatusAndBody<OrderResponse>(HttpStatusCode.Created);
        createOrder.Headers.Location!.ToString().Should().EndWith($"{OrdersUrl}/{order.Id}");
        order.Status.Should().Be("Pending");
        order.TotalAmount.Should().Be(102m);
        order.Items.Should().ContainSingle(item => item.UnitPrice == 25.50m && item.Quantity == 4);
        (await GetProductAsync(product.Id)).StockQuantity.Should().Be(6);

        var fetched = await (await _client.GetAsync($"{OrdersUrl}/{order.Id}"))
            .ShouldHaveStatusAndBody<OrderResponse>(HttpStatusCode.OK);

        fetched.Should().BeEquivalentTo(order, options => options
        .Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(ctx.Expectation, TimeSpan.FromMilliseconds(1)))
        .WhenTypeIs<DateTimeOffset>()
        .Using<DateTime>(ctx => ctx.Subject.Should().BeCloseTo(ctx.Expectation, TimeSpan.FromMilliseconds(1)))
        .WhenTypeIs<DateTime>());

        var cancelled = await (await _client.PostAsync($"{OrdersUrl}/{order.Id}/cancel", content: null))
            .ShouldHaveStatusAndBody<OrderResponse>(HttpStatusCode.OK);
        cancelled.Status.Should().Be("Cancelled");
        (await GetProductAsync(product.Id)).StockQuantity.Should().Be(10);

        await (await _client.PostAsync($"{OrdersUrl}/{order.Id}/cancel", content: null))
            .ShouldBeProblem(HttpStatusCode.Conflict, "Order.CannotCancel");
    }

    [Fact]
    public async Task CreateOrder_WithInsufficientStock_ReturnsConflictAndKeepsStock()
    {
        var product = await CreateProductAsync(price: 5m, stock: 2);

        var response = await _client.PostAsJsonAsync(OrdersUrl, new
        {
            customerName = "Bob",
            items = new[] { new { productId = product.Id, quantity = 3 } },
        });

        await response.ShouldBeProblem(HttpStatusCode.Conflict, "Product.InsufficientStock");
        (await GetProductAsync(product.Id)).StockQuantity.Should().Be(2);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidBody_ReturnsValidationProblem()
    {
        var response = await _client.PostAsJsonAsync(OrdersUrl, new { customerName = "", items = Array.Empty<object>() });

        await response.ShouldBeProblem(HttpStatusCode.BadRequest, "Validation.Failed");
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateSku_ReturnsConflict()
    {
        var product = await CreateProductAsync(price: 1m, stock: 1);

        var response = await _client.PostAsJsonAsync(ProductsUrl, new
        {
            name = "Duplicate",
            sku = product.Sku.ToLowerInvariant(),
            price = 1m,
            stockQuantity = 1,
        });

        await response.ShouldBeProblem(HttpStatusCode.Conflict, "Product.SkuAlreadyExists");
    }

    [Fact]
    public async Task ListProducts_AfterProductChange_ReturnsFreshData()
    {
        var product = await CreateProductAsync(price: 3m, stock: 1);
        var searchUrl = $"{ProductsUrl}?search={product.Name}";
        (await ListAsync(searchUrl)).Items.Should().ContainSingle(item => item.Price == 3m);

        var update = await _client.PutAsJsonAsync($"{ProductsUrl}/{product.Id}", new
        {
            name = product.Name,
            sku = product.Sku,
            price = 4m,
            stockQuantity = 1,
        });
        update.StatusCode.Should().Be(HttpStatusCode.OK);

        (await ListAsync(searchUrl)).Items.Should().ContainSingle(item => item.Price == 4m);

        (await _client.DeleteAsync($"{ProductsUrl}/{product.Id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await ListAsync(searchUrl)).Items.Should().BeEmpty();
        await (await _client.GetAsync($"{ProductsUrl}/{product.Id}")).ShouldBeProblem(HttpStatusCode.NotFound, "Product.NotFound");
    }

    [Fact]
    public async Task ReadinessProbe_WithDependenciesUp_IsHealthy()
    {
        var response = await _client.GetAsync("/health/ready");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain("\"status\":\"Healthy\"");
    }

    private async Task<ProductResponse> CreateProductAsync(decimal price, int stock)
    {
        var unique = Guid.NewGuid().ToString("N")[..12];
        var response = await _client.PostAsJsonAsync(ProductsUrl, new
        {
            name = $"Product-{unique}",
            sku = $"SKU-{unique}",
            price,
            stockQuantity = stock,
        });
        var product = await response.ShouldHaveStatusAndBody<ProductResponse>(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        return product;
    }

    private async Task<ProductResponse> GetProductAsync(Guid id) =>
        await (await _client.GetAsync($"{ProductsUrl}/{id}")).ShouldHaveStatusAndBody<ProductResponse>(HttpStatusCode.OK);

    private async Task<PagedResult<ProductResponse>> ListAsync(string url) =>
        await (await _client.GetAsync(url)).ShouldHaveStatusAndBody<PagedResult<ProductResponse>>(HttpStatusCode.OK);
}
