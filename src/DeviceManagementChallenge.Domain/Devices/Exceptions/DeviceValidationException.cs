namespace DeviceManagementChallenge.Domain.Devices.Exceptions;

public sealed class DeviceValidationException(string message) : DeviceDomainException(message);
