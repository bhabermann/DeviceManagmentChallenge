namespace DeviceManagementChallenge.Application.Abstractions.Persistence;

public interface IDeviceReadRepository
{
    Task<DeviceReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<DeviceReadModel>> ListAsync(DeviceReadFilter filter, CancellationToken cancellationToken);
}
