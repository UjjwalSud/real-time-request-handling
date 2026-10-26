using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestProcessing.Domain;

namespace RequestProcessing.Infrastructure.Persistence.Configuration.Application;

public sealed class DeviceCredentialConfiguration : IEntityTypeConfiguration<DeviceCredential>
{
    public void Configure(EntityTypeBuilder<DeviceCredential> builder)
    {
        builder.ToTable("DeviceCredentials");

        builder.HasKey(credential => credential.Id);
        builder.Property(credential => credential.Id).ValueGeneratedOnAdd();

        builder.Property(credential => credential.DeviceId).IsRequired();

        builder.Property(credential => credential.KeyHash)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(credential => credential.DeviceId);
        builder.HasIndex(credential => credential.KeyHash);
    }
}
