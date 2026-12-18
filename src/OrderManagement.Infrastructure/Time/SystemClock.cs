using OrderManagement.Application.Abstractions.Time;

namespace OrderManagement.Infrastructure.Time;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
