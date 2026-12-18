using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Products;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).ValueGeneratedNever();

        builder.Property(product => product.Name).HasMaxLength(ProductConstraints.NameMaxLength).IsRequired();
        builder.Property(product => product.Sku).HasMaxLength(ProductConstraints.SkuMaxLength).IsRequired();
        builder.Property(product => product.Price).HasPrecision(MoneyConstraints.Precision, MoneyConstraints.Scale);
        builder.Property(product => product.StockQuantity).IsRequired();
        builder.Property(product => product.CreatedAt).IsRequired();
        builder.Property(product => product.UpdatedAt).IsRequired();

        builder.HasIndex(product => product.Sku).IsUnique();
        builder.HasXminConcurrencyToken();
    }
}
