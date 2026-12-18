using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Common;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();

        builder.Property(order => order.CustomerName).HasMaxLength(OrderConstraints.CustomerNameMaxLength).IsRequired();
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(OrderConstraints.StatusMaxLength);
        builder.Property(order => order.TotalAmount).HasPrecision(MoneyConstraints.Precision, MoneyConstraints.Scale);
        builder.Property(order => order.CreatedAt).IsRequired();

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(OrderItemConfiguration.OrderIdPropertyName)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(order => order.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(order => order.Status);
        builder.HasIndex(order => order.CreatedAt);
        builder.HasXminConcurrencyToken();
    }
}
