namespace DeviceManagementChallenge.Api.Contracts;

public sealed record ReplaceDeviceRequest(string Name, string Brand, DeviceStateContract State);
