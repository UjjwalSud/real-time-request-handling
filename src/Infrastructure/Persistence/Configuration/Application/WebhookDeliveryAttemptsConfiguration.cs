using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestProcessing.Domain.Webhooks;

namespace RequestProcessing.Infrastructure.Persistence.Configuration.Application;

public sealed class WebhookDeliveryAttemptsConfiguration : IEntityTypeConfiguration<WebhookDeliveryAttempts>
{
    public void Configure(EntityTypeBuilder<WebhookDeliveryAttempts> builder)
    {
        builder.ToTable("WebhookDeliveryAttempts");

        builder.HasKey(attempt => attempt.Id);
        builder.Property(attempt => attempt.Id).ValueGeneratedOnAdd();

        builder.Property(attempt => attempt.FKWebhookRequestLogPKId).IsRequired();
        builder.HasIndex(attempt => attempt.FKWebhookRequestLogPKId);

        builder.Property(attempt => attempt.Status).IsRequired();

        builder.Property(attempt => attempt.DataSent)
            .HasColumnType("nvarchar(max)");

        builder.Property(attempt => attempt.Response)
            .HasColumnType("nvarchar(max)");
    }
}
