namespace OrderManagement.Domain.Common;

/// <summary>Storage constraints shared by every monetary amount.</summary>
public static class MoneyConstraints
{
    public const int Precision = 18;
    public const int Scale = 2;
}
