using DeviceManagementChallenge.Application.Abstractions.Time;

namespace DeviceManagementChallenge.Application.DependencyInjection;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
