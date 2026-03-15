using System.Reflection;

using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Domain.Devices.Exceptions;

namespace DeviceManagementChallenge.Tests.Unit.Domain;

public sealed class DeviceTests
{
    [Fact]
    public void Create_WithValidData_InitializesDevice()
    {
        var deviceId = Guid.NewGuid();
        var createdAt = new DateTimeOffset(2026, 3, 13, 12, 30, 0, TimeSpan.Zero);

        var device = Device.Create(deviceId, "iPhone 15", "Apple", DeviceState.Available, createdAt);

        Assert.Equal(deviceId, device.Id);
        Assert.Equal("iPhone 15", device.Name);
        Assert.Equal("Apple", device.Brand);
        Assert.Equal(DeviceState.Available, device.State);
        Assert.Equal(createdAt, device.CreatedAt);
    }

    [Fact]
    public void CreatedAt_HasNoPublicSetter()
    {
        var property = typeof(Device).GetProperty(nameof(Device.CreatedAt), BindingFlags.Instance | BindingFlags.Public);

        Assert.NotNull(property);
        Assert.False(property!.SetMethod?.IsPublic ?? false);
    }

    [Fact]
    public void Update_WhenDeviceIsInUse_RejectsNameChange()
    {
        var device = Device.Create(Guid.NewGuid(), "Galaxy S24", "Samsung", DeviceState.InUse, DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DeviceInUseMutationNotAllowedException>(() =>
            device.UpdateDetails("Galaxy S25", "Samsung", DeviceState.InUse));

        Assert.Equal("Name and brand cannot be changed while the device is in use.", exception.Message);
    }

    [Fact]
    public void Update_WhenDeviceIsInUse_RejectsBrandChange()
    {
        var device = Device.Create(Guid.NewGuid(), "Pixel 9", "Google", DeviceState.InUse, DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DeviceInUseMutationNotAllowedException>(() =>
            device.UpdateDetails("Pixel 9", "Alphabet", DeviceState.InUse));

        Assert.Equal("Name and brand cannot be changed while the device is in use.", exception.Message);
    }

    [Fact]
    public void Update_WhenDeviceIsNotInUse_AllowsNameBrandAndStateChanges()
    {
        var device = Device.Create(Guid.NewGuid(), "Xperia 1", "Sony", DeviceState.Available, DateTimeOffset.UtcNow);

        device.UpdateDetails("Xperia 1 VI", "Sony Mobile", DeviceState.Inactive);

        Assert.Equal("Xperia 1 VI", device.Name);
        Assert.Equal("Sony Mobile", device.Brand);
        Assert.Equal(DeviceState.Inactive, device.State);
    }

    [Fact]
    public void EnsureCanBeDeleted_WhenDeviceIsInUse_Throws()
    {
        var device = Device.Create(Guid.NewGuid(), "iPad Pro", "Apple", DeviceState.InUse, DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DeviceDeletionNotAllowedException>(device.EnsureCanBeDeleted);

        Assert.Equal("A device in use cannot be deleted.", exception.Message);
    }

    [Fact]
    public void Create_WithInvalidState_ThrowsValidationException()
    {
        var exception = Assert.Throws<DeviceValidationException>(() =>
            Device.Create(Guid.NewGuid(), "iPhone 15", "Apple", (DeviceState)999, DateTimeOffset.UtcNow));

        Assert.Equal("Device state is invalid.", exception.Message);
    }

    [Fact]
    public void Update_WithInvalidState_ThrowsValidationException()
    {
        var device = Device.Create(Guid.NewGuid(), "iPhone 15", "Apple", DeviceState.Available, DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DeviceValidationException>(() =>
            device.UpdateDetails("iPhone 15", "Apple", (DeviceState)999));

        Assert.Equal("Device state is invalid.", exception.Message);
    }
}
