using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Infrastructure.Persistence.Entities;

using Microsoft.EntityFrameworkCore;

namespace DeviceManagementChallenge.Infrastructure.Persistence.Repositories;

public sealed class DeviceWriteRepository(DeviceDbContext dbContext) : IDeviceWriteRepository
{
    private readonly Dictionary<Guid, (Device Aggregate, DeviceEntity Entity)> _trackedAggregates = [];

    public async Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Devices.SingleOrDefaultAsync(device => device.Id == id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        var aggregate = entity.ToDomain();
        _trackedAggregates[id] = (aggregate, entity);

        return aggregate;
    }

    public Task AddAsync(Device device, CancellationToken cancellationToken)
    {
        var entity = device.ToEntity();
        dbContext.Devices.Add(entity);
        _trackedAggregates[device.Id] = (device, entity);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Device device, CancellationToken cancellationToken)
    {
        if (_trackedAggregates.TryGetValue(device.Id, out var tracked))
        {
            dbContext.Devices.Remove(tracked.Entity);
            _trackedAggregates.Remove(device.Id);
            return Task.CompletedTask;
        }

        var entity = device.ToEntity();
        dbContext.Entry(entity).State = EntityState.Deleted;
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        foreach (var trackedAggregate in _trackedAggregates.Values)
        {
            trackedAggregate.Entity.Apply(trackedAggregate.Aggregate);
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The device was modified by another request. Retry the operation.", exception);
        }
    }
}
