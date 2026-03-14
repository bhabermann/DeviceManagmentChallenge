using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Exceptions;

namespace DeviceManagementChallenge.Application.Devices.Commands.PatchDevice;

public sealed class PatchDeviceCommandHandler(IDeviceWriteRepository repository)
    : ICommandHandler<PatchDeviceCommand, DeviceDto>
{
    public async Task<DeviceDto> Handle(PatchDeviceCommand command, CancellationToken cancellationToken)
    {
        if (command.CreatedAt.HasValue)
        {
            throw new RequestValidationException("CreatedAt cannot be updated.");
        }

        var device = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Device '{command.Id}' was not found.");

        var targetName = command.Name ?? device.Name;
        var targetBrand = command.Brand ?? device.Brand;
        var targetState = command.State ?? device.State;

        device.UpdateDetails(targetName, targetBrand, targetState);

        await repository.SaveChangesAsync(cancellationToken);

        return device.ToDto();
    }
}
