using DeviceManagementChallenge.Application.Abstractions.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DeviceManagementChallenge.Infrastructure.Persistence.Repositories;

public sealed class DeviceReadRepository(DeviceDbContext dbContext) : IDeviceReadRepository
{
    public async Task<DeviceReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Devices
            .AsNoTracking()
            .SingleOrDefaultAsync(device => device.Id == id, cancellationToken);

        return entity?.ToReadModel();
    }

    public async Task<IReadOnlyCollection<DeviceReadModel>> ListAsync(DeviceReadFilter filter, CancellationToken cancellationToken)
    {
        var query = dbContext.Devices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            query = query.Where(device => device.Brand == filter.Brand);
        }

        if (filter.State.HasValue)
        {
            query = query.Where(device => device.State == filter.State.Value);
        }

        var entities = await query
            .OrderBy(device => device.CreatedAt)
            .ToListAsync(cancellationToken);

        return entities.Select(entity => entity.ToReadModel()).ToArray();
    }
}
