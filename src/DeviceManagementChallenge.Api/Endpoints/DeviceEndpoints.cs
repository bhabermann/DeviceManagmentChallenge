using DeviceManagementChallenge.Api.Contracts;
using DeviceManagementChallenge.Api.Mappings;
using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;
using DeviceManagementChallenge.Application.Devices.Commands.DeleteDevice;
using DeviceManagementChallenge.Application.Devices.Commands.PatchDevice;
using DeviceManagementChallenge.Application.Devices.Commands.ReplaceDevice;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Devices.Queries.GetDeviceById;
using DeviceManagementChallenge.Application.Devices.Queries.ListDevices;

namespace DeviceManagementChallenge.Api.Endpoints;

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/devices")
            .WithTags("Devices");

        group.MapPost(
                "/",
                async (CreateDeviceRequest request, ICommandHandler<CreateDeviceCommand, DeviceDto> handler, CancellationToken cancellationToken) =>
                {
                    var device = await handler.Handle(
                        new CreateDeviceCommand(request.Name, request.Brand, request.State.ToDomain()),
                        cancellationToken);

                    return Results.Created($"/devices/{device.Id}", device.ToResponse());
                })
            .WithName("CreateDevice")
            .WithSummary("Creates a new device.");

        group.MapGet(
                "/{id:guid}",
                async (Guid id, IQueryHandler<GetDeviceByIdQuery, DeviceDto> handler, CancellationToken cancellationToken) =>
                {
                    var device = await handler.Handle(new GetDeviceByIdQuery(id), cancellationToken);
                    return Results.Ok(device.ToResponse());
                })
            .WithName("GetDeviceById")
            .WithSummary("Gets a device by id.");

        group.MapGet(
                "/",
                async (string? brand, DeviceStateContract? state, IQueryHandler<ListDevicesQuery, IReadOnlyCollection<DeviceDto>> handler, CancellationToken cancellationToken) =>
                {
                    var devices = await handler.Handle(new ListDevicesQuery(brand, state?.ToDomain()), cancellationToken);
                    return Results.Ok(devices.Select(device => device.ToResponse()));
                })
            .WithName("ListDevices")
            .WithSummary("Lists devices with optional brand and state filters.");

        group.MapPut(
                "/{id:guid}",
                async (Guid id, ReplaceDeviceRequest request, ICommandHandler<ReplaceDeviceCommand, DeviceDto> handler, CancellationToken cancellationToken) =>
                {
                    var device = await handler.Handle(
                        new ReplaceDeviceCommand(id, request.Name, request.Brand, request.State.ToDomain()),
                        cancellationToken);

                    return Results.Ok(device.ToResponse());
                })
            .WithName("ReplaceDevice")
            .WithSummary("Replaces an existing device.");

        group.MapPatch(
                "/{id:guid}",
                async (Guid id, PatchDeviceRequest request, ICommandHandler<PatchDeviceCommand, DeviceDto> handler, CancellationToken cancellationToken) =>
                {
                    var device = await handler.Handle(
                        new PatchDeviceCommand(id, request.Name, request.Brand, request.State?.ToDomain()),
                        cancellationToken);

                    return Results.Ok(device.ToResponse());
                })
            .WithName("PatchDevice")
            .WithSummary("Partially updates a device.");

        group.MapDelete(
                "/{id:guid}",
                async (Guid id, ICommandHandler<DeleteDeviceCommand, bool> handler, CancellationToken cancellationToken) =>
                {
                    await handler.Handle(new DeleteDeviceCommand(id), cancellationToken);
                    return Results.NoContent();
                })
            .WithName("DeleteDevice")
            .WithSummary("Deletes a device.");

        return endpoints;
    }
}
