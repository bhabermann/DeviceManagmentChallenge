using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Queries.ListDevices;

public sealed record ListDevicesQuery(string? Brand, DeviceState? State);
