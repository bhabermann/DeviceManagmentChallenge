using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Commands.ReplaceDevice;

public sealed record ReplaceDeviceCommand(Guid Id, string Name, string Brand, DeviceState State);
