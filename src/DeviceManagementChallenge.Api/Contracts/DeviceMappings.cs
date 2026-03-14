using DeviceManagementChallenge.Application.Devices.Models;

namespace DeviceManagementChallenge.Api.Contracts;

public static class DeviceMappings
{
    public static DeviceResponse ToResponse(this DeviceDto device) =>
        new(device.Id, device.Name, device.Brand, device.State, device.CreatedAt);
}
