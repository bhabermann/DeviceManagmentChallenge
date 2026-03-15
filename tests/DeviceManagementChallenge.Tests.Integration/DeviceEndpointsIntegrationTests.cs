using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using DeviceManagementChallenge.Api.Contracts;
using DeviceManagementChallenge.Tests.Integration.Infrastructure;

using Microsoft.AspNetCore.Mvc;

namespace DeviceManagementChallenge.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public sealed class DeviceEndpointsIntegrationTests(DeviceApiFactory factory) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private HttpClient _client = null!;

    public Task InitializeAsync()
    {
        _client = factory.CreateClient();
        return factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Post_ThenGet_ReturnsCreatedDevice()
    {
        var created = await CreateDeviceAsync("iPhone 15", "Apple", DeviceStateContract.Available);

        var response = await _client.GetAsync($"/devices/{created.Id}");

        var device = await response.Content.ReadFromJsonAsync<DeviceResponse>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(device);
        Assert.Equal(created.Id, device!.Id);
        Assert.Equal("iPhone 15", device.Name);
        Assert.Equal(DeviceStateContract.Available, device.State);
    }

    [Fact]
    public async Task Get_List_FiltersByBrandAndState()
    {
        await CreateDeviceAsync("iPhone 15", "Apple", DeviceStateContract.Available);
        await CreateDeviceAsync("iPhone 16", "Apple", DeviceStateContract.InUse);
        await CreateDeviceAsync("Pixel 9", "Google", DeviceStateContract.InUse);

        var response = await _client.GetAsync("/devices?brand=Apple&state=InUse");

        var devices = await response.Content.ReadFromJsonAsync<DeviceResponse[]>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var device = Assert.Single(devices!);
        Assert.Equal("iPhone 16", device.Name);
        Assert.Equal(DeviceStateContract.InUse, device.State);
    }

    [Fact]
    public async Task Put_Patch_And_Delete_Workflow_Succeeds()
    {
        var created = await CreateDeviceAsync("Pixel 9", "Google", DeviceStateContract.Available);

        using var replaceResponse = await _client.PutAsJsonAsync(
            $"/devices/{created.Id}",
            new { name = "Pixel 10", brand = "Google", state = "Inactive" },
            JsonOptions);

        var replaced = await replaceResponse.Content.ReadFromJsonAsync<DeviceResponse>(JsonOptions);

        using var patchResponse = await _client.PatchAsync(
            $"/devices/{created.Id}",
            JsonContent.Create(new { brand = "Google LLC", state = "Available" }, options: JsonOptions));

        var patched = await patchResponse.Content.ReadFromJsonAsync<DeviceResponse>(JsonOptions);

        using var deleteResponse = await _client.DeleteAsync($"/devices/{created.Id}");
        using var getAfterDeleteResponse = await _client.GetAsync($"/devices/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, replaceResponse.StatusCode);
        Assert.Equal("Pixel 10", replaced!.Name);
        Assert.Equal(DeviceStateContract.Inactive, replaced.State);

        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        Assert.Equal("Google LLC", patched!.Brand);
        Assert.Equal(DeviceStateContract.Available, patched.State);

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getAfterDeleteResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenDeviceIsInUse_ReturnsConflictProblemDetails()
    {
        var created = await CreateDeviceAsync("iPad Pro", "Apple", DeviceStateContract.InUse);

        using var response = await _client.DeleteAsync($"/devices/{created.Id}");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(JsonOptions);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(problem);
        Assert.Equal(409, problem!.Status);
        Assert.Equal("Conflict", problem.Title);
    }

    [Fact]
    public async Task Post_WithInvalidState_ReturnsBadRequest()
    {
        const string body = """
            {
              "name": "iPhone 15",
              "brand": "Apple",
              "state": 999
            }
            """;

        using var response = await _client.PostAsync(
            "/devices",
            new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<DeviceResponse> CreateDeviceAsync(string name, string brand, DeviceStateContract state)
    {
        using var response = await _client.PostAsJsonAsync(
            "/devices",
            new { name, brand, state = state.ToString() },
            JsonOptions);

        var device = await response.Content.ReadFromJsonAsync<DeviceResponse>(JsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return device!;
    }
}
