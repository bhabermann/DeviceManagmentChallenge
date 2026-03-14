using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Abstractions.Persistence;

public interface IDeviceWriteRepository
{
    Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Device device, CancellationToken cancellationToken);

    Task RemoveAsync(Device device, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
