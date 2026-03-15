using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Identifiers;
using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Application.Abstractions.Time;
using DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;
using DeviceManagementChallenge.Application.Devices.Commands.DeleteDevice;
using DeviceManagementChallenge.Application.Devices.Commands.PatchDevice;
using DeviceManagementChallenge.Application.Devices.Commands.ReplaceDevice;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Devices.Queries.GetDeviceById;
using DeviceManagementChallenge.Application.Devices.Queries.ListDevices;
using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Domain.Devices.Exceptions;

namespace DeviceManagementChallenge.Tests.Unit.Application;

public sealed class DeviceHandlersTests
{
    [Fact]
    public async Task CreateCommand_PersistsDeviceAndReturnsDto()
    {
        var deviceId = Guid.NewGuid();
        var createdAt = new DateTimeOffset(2026, 3, 15, 12, 0, 0, TimeSpan.Zero);
        var repository = new FakeDeviceWriteRepository();
        ICommandHandler<CreateDeviceCommand, DeviceDto> handler = new CreateDeviceCommandHandler(
            repository,
            new FakeGuidGenerator(deviceId),
            new FakeClock(createdAt));

        var result = await handler.Handle(new CreateDeviceCommand("iPhone 15", "Apple", DeviceState.Available), CancellationToken.None);

        Assert.Equal(deviceId, result.Id);
        Assert.Equal("iPhone 15", result.Name);
        Assert.Equal("Apple", result.Brand);
        Assert.Equal(DeviceState.Available, result.State);
        Assert.Equal(createdAt, result.CreatedAt);
        Assert.Single(repository.StoredDevices);
    }

    [Fact]
    public async Task ReplaceCommand_UpdatesAllowedFields()
    {
        var existingDevice = Device.Create(Guid.NewGuid(), "iPhone 15", "Apple", DeviceState.Available, DateTimeOffset.UtcNow);
        var repository = new FakeDeviceWriteRepository(existingDevice);
        ICommandHandler<ReplaceDeviceCommand, DeviceDto> handler = new ReplaceDeviceCommandHandler(repository);

        var result = await handler.Handle(
            new ReplaceDeviceCommand(existingDevice.Id, "iPhone 16", "Apple Pro", DeviceState.Inactive),
            CancellationToken.None);

        Assert.Equal("iPhone 16", result.Name);
        Assert.Equal("Apple Pro", result.Brand);
        Assert.Equal(DeviceState.Inactive, result.State);
    }

    [Fact]
    public async Task PatchCommand_UpdatesOnlyProvidedFields()
    {
        var existingDevice = Device.Create(Guid.NewGuid(), "Pixel 9", "Google", DeviceState.Available, DateTimeOffset.UtcNow);
        var repository = new FakeDeviceWriteRepository(existingDevice);
        ICommandHandler<PatchDeviceCommand, DeviceDto> handler = new PatchDeviceCommandHandler(repository);

        var result = await handler.Handle(
            new PatchDeviceCommand(existingDevice.Id, null, "Google LLC", DeviceState.Inactive),
            CancellationToken.None);

        Assert.Equal("Pixel 9", result.Name);
        Assert.Equal("Google LLC", result.Brand);
        Assert.Equal(DeviceState.Inactive, result.State);
    }

    [Fact]
    public async Task GetByIdQuery_WhenDeviceDoesNotExist_ThrowsNotFound()
    {
        IQueryHandler<GetDeviceByIdQuery, DeviceDto> handler = new GetDeviceByIdQueryHandler(new FakeDeviceReadRepository());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() =>
            handler.Handle(new GetDeviceByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task ListQuery_FiltersByBrandAndState()
    {
        var devices = new[]
        {
            new DeviceReadModel(Guid.NewGuid(), "iPhone 15", "Apple", DeviceState.Available, DateTimeOffset.UtcNow),
            new DeviceReadModel(Guid.NewGuid(), "iPhone 16", "Apple", DeviceState.InUse, DateTimeOffset.UtcNow),
            new DeviceReadModel(Guid.NewGuid(), "Pixel 9", "Google", DeviceState.InUse, DateTimeOffset.UtcNow)
        };

        IQueryHandler<ListDevicesQuery, IReadOnlyCollection<DeviceDto>> handler = new ListDevicesQueryHandler(new FakeDeviceReadRepository(devices));

        var result = await handler.Handle(new ListDevicesQuery("Apple", DeviceState.InUse), CancellationToken.None);

        var device = Assert.Single(result);
        Assert.Equal("iPhone 16", device.Name);
    }

    [Fact]
    public async Task DeleteCommand_WhenDeviceIsInUse_PropagatesDomainRule()
    {
        var existingDevice = Device.Create(Guid.NewGuid(), "iPad Pro", "Apple", DeviceState.InUse, DateTimeOffset.UtcNow);
        var repository = new FakeDeviceWriteRepository(existingDevice);
        ICommandHandler<DeleteDeviceCommand, bool> handler = new DeleteDeviceCommandHandler(repository);

        await Assert.ThrowsAsync<DeviceDeletionNotAllowedException>(() =>
            handler.Handle(new DeleteDeviceCommand(existingDevice.Id), CancellationToken.None));
    }

    private sealed class FakeDeviceWriteRepository : IDeviceWriteRepository
    {
        private readonly Dictionary<Guid, Device> _devices = [];

        public FakeDeviceWriteRepository(params Device[] devices)
        {
            foreach (var device in devices)
            {
                _devices[device.Id] = device;
            }
        }

        public IReadOnlyCollection<Device> StoredDevices => _devices.Values.ToArray();

        public Task AddAsync(Device device, CancellationToken cancellationToken)
        {
            _devices[device.Id] = device;
            return Task.CompletedTask;
        }

        public Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            _devices.TryGetValue(id, out var device);
            return Task.FromResult(device);
        }

        public Task RemoveAsync(Device device, CancellationToken cancellationToken)
        {
            _devices.Remove(device.Id);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeDeviceReadRepository(IEnumerable<DeviceReadModel>? seed = null) : IDeviceReadRepository
    {
        private readonly List<DeviceReadModel> _devices = seed?.ToList() ?? [];

        public Task<DeviceReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(_devices.SingleOrDefault(device => device.Id == id));
        }

        public Task<IReadOnlyCollection<DeviceReadModel>> ListAsync(DeviceReadFilter filter, CancellationToken cancellationToken)
        {
            IEnumerable<DeviceReadModel> query = _devices;

            if (!string.IsNullOrWhiteSpace(filter.Brand))
            {
                query = query.Where(device => device.Brand == filter.Brand);
            }

            if (filter.State.HasValue)
            {
                query = query.Where(device => device.State == filter.State.Value);
            }

            return Task.FromResult<IReadOnlyCollection<DeviceReadModel>>(query.OrderBy(device => device.CreatedAt).ToArray());
        }
    }

    private sealed class FakeGuidGenerator(Guid value) : IGuidGenerator
    {
        public Guid NewGuid() => value;
    }

    private sealed class FakeClock(DateTimeOffset utcNow) : IClock
    {
        public DateTimeOffset UtcNow => utcNow;
    }
}
