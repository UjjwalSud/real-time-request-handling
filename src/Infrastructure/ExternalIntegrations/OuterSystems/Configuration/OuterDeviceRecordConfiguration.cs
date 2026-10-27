using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.Configuration;

public sealed class OuterDeviceRecordConfiguration : IEntityTypeConfiguration<OuterDeviceRecord>
{
    public void Configure(EntityTypeBuilder<OuterDeviceRecord> builder)
    {
        builder.ToTable("OuterDevices");

        builder.HasKey(device => device.Id);
        builder.Property(device => device.Id).ValueGeneratedOnAdd();

        builder.Property(device => device.OuterSystemId).IsRequired();

        builder.Property(device => device.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(device => device.Key)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(device => device.Key);
    }
}
