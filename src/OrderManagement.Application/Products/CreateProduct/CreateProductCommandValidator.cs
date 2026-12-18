using FluentValidation;

namespace OrderManagement.Application.Products.CreateProduct;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name).ValidProductName();
        RuleFor(command => command.Sku).ValidSku();
        RuleFor(command => command.Price).ValidPrice();
        RuleFor(command => command.StockQuantity).ValidStockQuantity();
    }
}
