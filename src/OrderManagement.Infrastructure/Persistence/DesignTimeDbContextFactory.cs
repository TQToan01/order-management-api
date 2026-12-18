using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrderManagement.Infrastructure.Persistence;

/// <summary>Used only by <c>dotnet ef</c> to generate migrations; needs no live database or configuration.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrderManagementDbContext>
{
    public OrderManagementDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<OrderManagementDbContext>().UseNpgsql().Options);
}
