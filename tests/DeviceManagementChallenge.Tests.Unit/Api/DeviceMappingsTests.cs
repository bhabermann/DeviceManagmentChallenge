using DeviceManagementChallenge.Api.Contracts;
using DeviceManagementChallenge.Api.Mappings;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Domain.Devices;

namespace DeviceManagementChallenge.Tests.Unit.Api;

public sealed class DeviceMappingsTests
{
    [Fact]
    public void ToDomain_WithInvalidContractState_ThrowsValidationException()
    {
        var exception = Assert.Throws<RequestValidationException>(() => ((DeviceStateContract)999).ToDomain());

        Assert.Equal("State is invalid.", exception.Message);
    }

    [Fact]
    public void ToResponse_MapsDomainStateToApiContract()
    {
        var dto = new DeviceDto(Guid.NewGuid(), "iPhone 15", "Apple", DeviceState.InUse, DateTimeOffset.UtcNow);

        var response = dto.ToResponse();

        Assert.Equal(DeviceStateContract.InUse, response.State);
    }
}
