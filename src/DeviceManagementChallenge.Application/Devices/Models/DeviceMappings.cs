using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Models;

public static class DeviceMappings
{
    public static DeviceDto ToDto(this Device device) =>
        new(device.Id, device.Name, device.Brand, device.State, device.CreatedAt);

    public static DeviceDto ToDto(this DeviceReadModel device) =>
        new(device.Id, device.Name, device.Brand, device.State, device.CreatedAt);
}
