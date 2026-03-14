using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Api.Contracts;

public sealed record DeviceResponse(
    Guid Id,
    string Name,
    string Brand,
    DeviceState State,
    DateTimeOffset CreatedAt);
