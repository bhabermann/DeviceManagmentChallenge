using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;

public sealed record CreateDeviceCommand(string Name, string Brand, DeviceState State);
