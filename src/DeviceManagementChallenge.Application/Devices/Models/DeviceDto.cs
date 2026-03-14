using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Devices.Models;

public sealed record DeviceDto(
    Guid Id,
    string Name,
    string Brand,
    DeviceState State,
    DateTimeOffset CreatedAt);
