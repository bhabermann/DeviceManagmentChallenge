using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Infrastructure.Persistence;
using DeviceManagementChallenge.Infrastructure.Persistence.Entities;
using DeviceManagementChallenge.Infrastructure.Persistence.Repositories;
using DeviceManagementChallenge.Tests.Integration.Infrastructure;

using Microsoft.EntityFrameworkCore;

namespace DeviceManagementChallenge.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public sealed class DeviceRepositoriesIntegrationTests(DeviceApiFactory factory) : IAsyncLifetime
{
    public Task InitializeAsync() => factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task ReadRepository_ListAsync_UsesExactBrandMatch_AndOrdersByCreatedAt()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Devices.AddRange(
            new DeviceEntity
            {
                Id = Guid.NewGuid(),
                Name = "iPhone 16",
                Brand = "Apple",
                State = DeviceState.InUse,
                CreatedAt = new DateTimeOffset(2026, 3, 15, 10, 0, 0, TimeSpan.Zero)
            },
            new DeviceEntity
            {
                Id = Guid.NewGuid(),
                Name = "iPhone 15",
                Brand = "Apple",
                State = DeviceState.Available,
                CreatedAt = new DateTimeOffset(2026, 3, 15, 9, 0, 0, TimeSpan.Zero)
            },
            new DeviceEntity
            {
                Id = Guid.NewGuid(),
                Name = "iPhone Lower",
                Brand = "apple",
                State = DeviceState.Available,
                CreatedAt = new DateTimeOffset(2026, 3, 15, 8, 0, 0, TimeSpan.Zero)
            });

        await dbContext.SaveChangesAsync();

        var repository = new DeviceReadRepository(CreateDbContext());

        var devices = await repository.ListAsync(new DeviceReadFilter("Apple", null), CancellationToken.None);

        Assert.Collection(
            devices,
            device => Assert.Equal("iPhone 15", device.Name),
            device => Assert.Equal("iPhone 16", device.Name));
    }

    [Fact]
    public async Task WriteRepository_SaveChangesAsync_WhenConcurrentUpdateOccurs_ThrowsConflict()
    {
        var deviceId = Guid.NewGuid();

        await using (var seedContext = CreateDbContext())
        {
            seedContext.Devices.Add(new DeviceEntity
            {
                Id = deviceId,
                Name = "iPhone 15",
                Brand = "Apple",
                State = DeviceState.Available,
                CreatedAt = DateTimeOffset.UtcNow
            });

            await seedContext.SaveChangesAsync();
        }

        await using var firstContext = CreateDbContext();
        await using var secondContext = CreateDbContext();

        var firstRepository = new DeviceWriteRepository(firstContext);
        var secondRepository = new DeviceWriteRepository(secondContext);

        var firstDevice = await firstRepository.GetByIdAsync(deviceId, CancellationToken.None);
        var secondDevice = await secondRepository.GetByIdAsync(deviceId, CancellationToken.None);

        Assert.NotNull(firstDevice);
        Assert.NotNull(secondDevice);

        firstDevice!.UpdateDetails("iPhone 15 Pro", "Apple", DeviceState.Available);
        await firstRepository.SaveChangesAsync(CancellationToken.None);

        secondDevice!.UpdateDetails("iPhone 15 Max", "Apple", DeviceState.Available);

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() =>
            secondRepository.SaveChangesAsync(CancellationToken.None));
    }

    private DeviceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DeviceDbContext>()
            .UseNpgsql(factory.ConnectionString)
            .Options;

        return new DeviceDbContext(options);
    }
}
