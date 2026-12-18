using FluentValidation;
using OrderManagement.Application.Common.Paging;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products.GetProducts;

internal sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(query => query.Page).ValidPage();
        RuleFor(query => query.PageSize).ValidPageSize();
        RuleFor(query => query.Search).MaximumLength(ProductConstraints.NameMaxLength);
    }
}
