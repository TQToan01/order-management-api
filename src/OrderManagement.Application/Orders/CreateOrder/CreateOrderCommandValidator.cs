using FluentValidation;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.Orders.CreateOrder;

internal sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerName).NotEmpty().MaximumLength(OrderConstraints.CustomerNameMaxLength);

        RuleFor(command => command.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(items => items.Count <= OrderConstraints.MaxItemsPerOrder)
            .WithMessage($"An order cannot contain more than {OrderConstraints.MaxItemsPerOrder} items.")
            .Must(HaveDistinctProducts)
            .WithMessage("Each product may appear only once per order.");

        RuleForEach(command => command.Items).ChildRules(item =>
        {
            item.RuleFor(line => line.ProductId).NotEmpty();
            item.RuleFor(line => line.Quantity).GreaterThan(0);
        });
    }

    private static bool HaveDistinctProducts(IReadOnlyList<CreateOrderItem> items) =>
        items.Select(item => item.ProductId).Distinct().Count() == items.Count;
}
