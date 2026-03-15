using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Api.Contracts;
using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Api.Mappings;

public static class DeviceMappings
{
    public static DeviceResponse ToResponse(this DeviceDto device) =>
        new(device.Id, device.Name, device.Brand, device.State.ToContract(), device.CreatedAt);

    public static DeviceState ToDomain(this DeviceStateContract state)
    {
        if (!Enum.IsDefined(state))
        {
            throw new RequestValidationException("State is invalid.");
        }

        return state switch
        {
            DeviceStateContract.Available => DeviceState.Available,
            DeviceStateContract.InUse => DeviceState.InUse,
            DeviceStateContract.Inactive => DeviceState.Inactive,
            _ => throw new RequestValidationException("State is invalid.")
        };
    }

    public static DeviceStateContract ToContract(this DeviceState state) =>
        state switch
        {
            DeviceState.Available => DeviceStateContract.Available,
            DeviceState.InUse => DeviceStateContract.InUse,
            DeviceState.Inactive => DeviceStateContract.Inactive,
            _ => throw new RequestValidationException("State is invalid.")
        };
}
