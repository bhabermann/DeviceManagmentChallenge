using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DeviceManagementChallenge.Infrastructure.Persistence;

public sealed class DesignTimeDeviceDbContextFactory : IDesignTimeDbContextFactory<DeviceDbContext>
{
    public DeviceDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<DeviceDbContext>();
        builder.UseNpgsql("Host=localhost;Port=5432;Database=device_management;Username=postgres;Password=postgres");

        return new DeviceDbContext(builder.Options);
    }
}
