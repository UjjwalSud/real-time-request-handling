using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.Configuration;

public sealed class OuterSystemRecordConfiguration : IEntityTypeConfiguration<OuterSystemRecord>
{
    public void Configure(EntityTypeBuilder<OuterSystemRecord> builder)
    {
        builder.ToTable("OuterSystems");

        builder.HasKey(system => system.Id);
        builder.Property(system => system.Id).ValueGeneratedOnAdd();

        builder.Property(system => system.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasMany(system => system.Devices)
            .WithOne(device => device.OuterSystem)
            .HasForeignKey(device => device.OuterSystemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
