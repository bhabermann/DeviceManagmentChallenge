using DeviceManagementChallenge.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DeviceManagementChallenge.Api.Infrastructure;

public static class MigrationExtensions
{
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DeviceDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
