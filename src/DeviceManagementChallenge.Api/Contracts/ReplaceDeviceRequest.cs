using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Api.Contracts;

public sealed record ReplaceDeviceRequest(string Name, string Brand, DeviceState State);
