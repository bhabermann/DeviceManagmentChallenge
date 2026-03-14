using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Exceptions;

namespace DeviceManagementChallenge.Application.Devices.Commands.DeleteDevice;

public sealed class DeleteDeviceCommandHandler(IDeviceWriteRepository repository)
    : ICommandHandler<DeleteDeviceCommand, bool>
{
    public async Task<bool> Handle(DeleteDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Device '{command.Id}' was not found.");

        device.EnsureCanBeDeleted();

        await repository.RemoveAsync(device, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
