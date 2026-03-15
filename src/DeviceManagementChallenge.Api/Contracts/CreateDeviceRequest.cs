namespace DeviceManagementChallenge.Api.Contracts;

public sealed record CreateDeviceRequest(string Name, string Brand, DeviceStateContract State);
