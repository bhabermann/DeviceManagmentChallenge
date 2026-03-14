using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Exceptions;

namespace DeviceManagementChallenge.Application.Devices.Queries.GetDeviceById;

public sealed class GetDeviceByIdQueryHandler(IDeviceReadRepository repository)
    : IQueryHandler<GetDeviceByIdQuery, DeviceDto>
{
    public async Task<DeviceDto> Handle(GetDeviceByIdQuery query, CancellationToken cancellationToken)
    {
        var device = await repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Device '{query.Id}' was not found.");

        return device.ToDto();
    }
}
