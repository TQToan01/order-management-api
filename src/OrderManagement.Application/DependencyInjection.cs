using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Application.Common.Validation;
using OrderManagement.Application.Products.Caching;

namespace OrderManagement.Application;

public static class DependencyInjection
{
    private static readonly (Type Handler, Type Decorator)[] HandlerDecorators =
    [
        (typeof(ICommandHandler<,>), typeof(ValidationCommandHandlerDecorator<,>)),
        (typeof(ICommandHandler<>), typeof(ValidationCommandHandlerDecorator<>)),
        (typeof(IQueryHandler<,>), typeof(ValidationQueryHandlerDecorator<,>)),
    ];

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Scoped, includeInternalTypes: true);
        services.AddHandlersWithValidation(assembly);
        services.AddScoped<IProductListCache, ProductListCache>();

        return services;
    }

    /// <summary>
    /// Registers every command/query handler in <paramref name="assembly"/> behind its handler interface,
    /// wrapped in a validation decorator so validation always runs before the handler.
    /// </summary>
    private static void AddHandlersWithValidation(this IServiceCollection services, Assembly assembly)
    {
        var candidates = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var implementation in candidates)
        {
            foreach (var service in implementation.GetInterfaces().Where(type => type.IsGenericType))
            {
                var decorator = HandlerDecorators
                    .Where(pair => pair.Handler == service.GetGenericTypeDefinition())
                    .Select(pair => pair.Decorator.MakeGenericType(service.GenericTypeArguments))
                    .FirstOrDefault();

                if (decorator is null)
                {
                    continue;
                }

                services.AddScoped(implementation);
                services.AddScoped(service, provider => ActivatorUtilities.CreateInstance(
                    provider,
                    decorator,
                    provider.GetRequiredService(implementation)));
            }
        }
    }
}
