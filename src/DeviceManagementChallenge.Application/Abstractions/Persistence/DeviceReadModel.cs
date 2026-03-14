using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Application.Abstractions.Persistence;

public sealed record DeviceReadModel(
    Guid Id,
    string Name,
    string Brand,
    DeviceState State,
    DateTimeOffset CreatedAt);
