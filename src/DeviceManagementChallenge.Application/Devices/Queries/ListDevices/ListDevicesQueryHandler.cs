using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Devices.Models;

namespace DeviceManagementChallenge.Application.Devices.Queries.ListDevices;

public sealed class ListDevicesQueryHandler(IDeviceReadRepository repository)
    : IQueryHandler<ListDevicesQuery, IReadOnlyCollection<DeviceDto>>
{
    public async Task<IReadOnlyCollection<DeviceDto>> Handle(ListDevicesQuery query, CancellationToken cancellationToken)
    {
        var devices = await repository.ListAsync(new DeviceReadFilter(query.Brand, query.State), cancellationToken);

        return devices.Select(device => device.ToDto()).ToArray();
    }
}
