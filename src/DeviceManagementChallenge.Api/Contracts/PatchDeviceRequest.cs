using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Api.Contracts;

public sealed record PatchDeviceRequest(
    string? Name,
    string? Brand,
    DeviceState? State,
    DateTimeOffset? CreatedAt);
