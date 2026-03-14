using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Exceptions;

namespace DeviceManagementChallenge.Application.Devices.Commands.ReplaceDevice;

public sealed class ReplaceDeviceCommandHandler(IDeviceWriteRepository repository)
    : ICommandHandler<ReplaceDeviceCommand, DeviceDto>
{
    public async Task<DeviceDto> Handle(ReplaceDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Device '{command.Id}' was not found.");

        device.UpdateDetails(command.Name, command.Brand, command.State);

        await repository.SaveChangesAsync(cancellationToken);

        return device.ToDto();
    }
}
