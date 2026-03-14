using DeviceManagementChallenge.Application.Abstractions.Persistence;
using DeviceManagementChallenge.Infrastructure.Persistence;
using DeviceManagementChallenge.Infrastructure.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DeviceManagementChallenge.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<DeviceDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IDeviceWriteRepository, DeviceWriteRepository>();
        services.AddScoped<IDeviceReadRepository, DeviceReadRepository>();

        return services;
    }
}
