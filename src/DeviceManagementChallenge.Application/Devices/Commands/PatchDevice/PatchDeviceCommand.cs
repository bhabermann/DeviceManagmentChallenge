using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Commands.PatchDevice;

public sealed record PatchDeviceCommand(
    Guid Id,
    string? Name,
    string? Brand,
    DeviceState? State,
    DateTimeOffset? CreatedAt);
