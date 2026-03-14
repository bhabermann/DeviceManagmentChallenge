using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Abstractions.Persistence;

public sealed record DeviceReadFilter(string? Brand, DeviceState? State);
