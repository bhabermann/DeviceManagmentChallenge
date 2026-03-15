namespace DeviceManagementChallenge.Api.Contracts;

public sealed record PatchDeviceRequest(
    string? Name,
    string? Brand,
    DeviceStateContract? State);
