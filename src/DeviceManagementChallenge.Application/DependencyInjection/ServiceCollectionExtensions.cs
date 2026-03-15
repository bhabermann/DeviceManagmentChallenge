using DeviceManagementChallenge.Application.Abstractions.CQRS;
using DeviceManagementChallenge.Application.Abstractions.Identifiers;
using DeviceManagementChallenge.Application.Abstractions.Time;
using DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;
using DeviceManagementChallenge.Application.Devices.Commands.DeleteDevice;
using DeviceManagementChallenge.Application.Devices.Commands.PatchDevice;
using DeviceManagementChallenge.Application.Devices.Commands.ReplaceDevice;
using DeviceManagementChallenge.Application.Devices.Models;
using DeviceManagementChallenge.Application.Devices.Queries.GetDeviceById;
using DeviceManagementChallenge.Application.Devices.Queries.ListDevices;

using Microsoft.Extensions.DependencyInjection;

namespace DeviceManagementChallenge.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IGuidGenerator, SystemGuidGenerator>();
        services.AddScoped<ICommandHandler<CreateDeviceCommand, DeviceDto>, CreateDeviceCommandHandler>();
        services.AddScoped<ICommandHandler<ReplaceDeviceCommand, DeviceDto>, ReplaceDeviceCommandHandler>();
        services.AddScoped<ICommandHandler<PatchDeviceCommand, DeviceDto>, PatchDeviceCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteDeviceCommand, bool>, DeleteDeviceCommandHandler>();
        services.AddScoped<IQueryHandler<GetDeviceByIdQuery, DeviceDto>, GetDeviceByIdQueryHandler>();
        services.AddScoped<IQueryHandler<ListDevicesQuery, IReadOnlyCollection<DeviceDto>>, ListDevicesQueryHandler>();

        return services;
    }
}
