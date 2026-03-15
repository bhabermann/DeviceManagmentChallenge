using DeviceManagementChallenge.Application.Abstractions.Identifiers;

namespace DeviceManagementChallenge.Application.DependencyInjection;

internal sealed class SystemGuidGenerator : IGuidGenerator
{
    public Guid NewGuid() => Guid.NewGuid();
}
