using FluentValidation;
using OrderManagement.Application.Common.Paging;

namespace OrderManagement.Application.Orders.GetOrders;

internal sealed class GetOrdersQueryValidator : AbstractValidator<GetOrdersQuery>
{
    public GetOrdersQueryValidator()
    {
        RuleFor(query => query.Page).ValidPage();
        RuleFor(query => query.PageSize).ValidPageSize();
        RuleFor(query => query.Status).IsInEnum();
    }
}
