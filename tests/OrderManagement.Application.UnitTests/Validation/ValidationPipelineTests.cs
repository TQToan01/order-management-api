using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Abstractions.Caching;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Time;
using OrderManagement.Application.Common.Validation;
using OrderManagement.Application.Products;
using OrderManagement.Application.Products.CreateProduct;
using OrderManagement.Application.UnitTests.TestDoubles;

namespace OrderManagement.Application.UnitTests.Validation;

public sealed class ValidationPipelineTests
{
    [Fact]
    public async Task ResolvedHandler_WithInvalidCommand_ReturnsValidationErrorBeforeHandlerRuns()
    {
        var products = Substitute.For<IProductRepository>();
        await using var provider = new ServiceCollection()
            .AddApplication()
            .AddSingleton(products)
            .AddSingleton(Substitute.For<IOrderRepository>())
            .AddSingleton(Substitute.For<IUnitOfWork>())
            .AddSingleton(Substitute.For<ICacheService>())
            .AddSingleton<IClock, FixedClock>()
            .AddOptions()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        await using var scope = provider.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<CreateProductCommand, ProductResponse>>();

        var result = await handler.HandleAsync(new CreateProductCommand("", "", -1m, -1), CancellationToken.None);

        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Errors.Keys.Should().BeEquivalentTo(
            nameof(CreateProductCommand.Name),
            nameof(CreateProductCommand.Sku),
            nameof(CreateProductCommand.Price),
            nameof(CreateProductCommand.StockQuantity));
        await products.DidNotReceiveWithAnyArgs().SkuExistsAsync(default!, default, default);
    }
}
