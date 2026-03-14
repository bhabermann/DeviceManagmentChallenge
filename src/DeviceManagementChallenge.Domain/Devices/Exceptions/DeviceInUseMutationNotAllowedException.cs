namespace DeviceManagementChallenge.Domain.Devices.Exceptions;

public sealed class DeviceInUseMutationNotAllowedException()
    : DeviceDomainException("Name and brand cannot be changed while the device is in use.");
