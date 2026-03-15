using DeviceManagementChallenge.Infrastructure.Persistence.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceManagementChallenge.Infrastructure.Persistence.Configurations;

public sealed class DeviceEntityConfiguration : IEntityTypeConfiguration<DeviceEntity>
{
    public void Configure(EntityTypeBuilder<DeviceEntity> builder)
    {
        builder.ToTable("devices");

        builder.HasKey(device => device.Id);

        builder.Property(device => device.Version)
            .IsRowVersion();

        builder.Property(device => device.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(device => device.Brand)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(device => device.State)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(device => device.CreatedAt)
            .IsRequired();

        builder.HasIndex(device => device.Brand);
        builder.HasIndex(device => device.State);
    }
}
