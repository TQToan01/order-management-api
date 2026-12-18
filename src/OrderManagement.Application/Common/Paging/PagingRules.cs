using FluentValidation;

namespace OrderManagement.Application.Common.Paging;

internal static class PagingRules
{
    public static IRuleBuilderOptions<T, int> ValidPage<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThanOrEqualTo(PagingDefaults.FirstPage);

    public static IRuleBuilderOptions<T, int> ValidPageSize<T>(this IRuleBuilder<T, int> rule) =>
        rule.InclusiveBetween(1, PagingDefaults.MaxPageSize);
}
