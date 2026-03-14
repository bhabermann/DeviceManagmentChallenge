using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Api.Contracts;

public sealed record CreateDeviceRequest(string Name, string Brand, DeviceState State);
