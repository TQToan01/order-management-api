using OrderManagement.Application.Abstractions.Time;

namespace OrderManagement.Application.UnitTests.TestDoubles;

internal sealed class FixedClock : IClock
{
    public static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    public DateTimeOffset UtcNow => Now;
}
