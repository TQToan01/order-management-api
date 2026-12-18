using FluentValidation;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Application.Products;

/// <summary>Input rules shared by the create and update product commands.</summary>
internal static class ProductRules
{
    private const string SkuPattern = "^[A-Za-z0-9][A-Za-z0-9._-]*$";

    public static IRuleBuilderOptions<T, string> ValidProductName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(ProductConstraints.NameMaxLength);

    public static IRuleBuilderOptions<T, string> ValidSku<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .MaximumLength(ProductConstraints.SkuMaxLength)
            .Matches(SkuPattern)
            .WithMessage("SKU may contain only letters, digits, '.', '_' and '-' and must start with a letter or digit.");

    public static IRuleBuilderOptions<T, decimal> ValidPrice<T>(this IRuleBuilder<T, decimal> rule) =>
        rule.GreaterThan(0).PrecisionScale(MoneyConstraints.Precision, MoneyConstraints.Scale, ignoreTrailingZeros: true);

    public static IRuleBuilderOptions<T, int> ValidStockQuantity<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThanOrEqualTo(0);
}
