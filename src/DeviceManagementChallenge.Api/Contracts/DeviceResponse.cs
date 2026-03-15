namespace DeviceManagementChallenge.Api.Contracts;

public sealed record DeviceResponse(
    Guid Id,
    string Name,
    string Brand,
    DeviceStateContract State,
    DateTimeOffset CreatedAt);
