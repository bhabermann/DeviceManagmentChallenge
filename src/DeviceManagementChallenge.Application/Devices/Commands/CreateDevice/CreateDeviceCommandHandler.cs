using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;

public sealed class CreateDeviceCommandHandler(IDeviceWriteRepository repository)
    : ICommandHandler<CreateDeviceCommand, DeviceDto>
{
    public async Task<DeviceDto> Handle(CreateDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = Device.Create(Guid.NewGuid(), command.Name, command.Brand, command.State, DateTimeOffset.UtcNow);

        await repository.AddAsync(device, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return device.ToDto();
    }
}
