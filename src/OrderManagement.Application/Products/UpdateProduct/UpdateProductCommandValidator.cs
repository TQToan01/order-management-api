using FluentValidation;

namespace OrderManagement.Application.Products.UpdateProduct;

internal sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.Name).ValidProductName();
        RuleFor(command => command.Sku).ValidSku();
        RuleFor(command => command.Price).ValidPrice();
        RuleFor(command => command.StockQuantity).ValidStockQuantity();
    }
}
