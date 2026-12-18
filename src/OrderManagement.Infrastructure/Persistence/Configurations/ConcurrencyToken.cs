using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

internal static class ConcurrencyToken
{
    /// <summary>Shadow property mapped by Npgsql to the PostgreSQL <c>xmin</c> system column.</summary>
    public const string PropertyName = "Version";

    public static void HasXminConcurrencyToken<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class =>
        builder.Property<uint>(PropertyName).IsRowVersion();
}
