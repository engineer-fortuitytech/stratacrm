using StrataCrm.Application.Abstractions;

namespace StrataCrm.Infrastructure;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
