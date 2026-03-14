namespace DeviceManagementChallenge.Application.Exceptions;

public sealed class ResourceNotFoundException(string message) : Exception(message);
