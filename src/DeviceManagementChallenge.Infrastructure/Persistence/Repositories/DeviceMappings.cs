using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Infrastructure.Persistence.Entities;

namespace DeviceManagementChallenge.Infrastructure.Persistence.Repositories;

internal static class DeviceMappings
{
    public static Device ToDomain(this DeviceEntity entity) =>
        Device.Create(entity.Id, entity.Name, entity.Brand, entity.State, entity.CreatedAt);

    public static DeviceReadModel ToReadModel(this DeviceEntity entity) =>
        new(entity.Id, entity.Name, entity.Brand, entity.State, entity.CreatedAt);

    public static DeviceEntity ToEntity(this Device device) =>
        new()
        {
            Id = device.Id,
            Name = device.Name,
            Brand = device.Brand,
            State = device.State,
            CreatedAt = device.CreatedAt
        };

    public static void Apply(this DeviceEntity entity, Device device)
    {
        entity.Name = device.Name;
        entity.Brand = device.Brand;
        entity.State = device.State;
    }
}
