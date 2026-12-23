using CommuteShield.Application.Abstractions;

namespace CommuteShield.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
