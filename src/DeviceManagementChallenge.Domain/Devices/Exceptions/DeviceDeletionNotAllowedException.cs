namespace DeviceManagementChallenge.Domain.Devices.Exceptions;

public sealed class DeviceDeletionNotAllowedException()
    : DeviceDomainException("A device in use cannot be deleted.");
