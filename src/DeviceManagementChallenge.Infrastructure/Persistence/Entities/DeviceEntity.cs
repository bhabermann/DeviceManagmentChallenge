using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Infrastructure.Persistence.Entities;

public sealed class DeviceEntity
{
    public Guid Id { get; set; }

    public uint Version { get; private set; }

    public string Name { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public DeviceState State { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
