using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RequestProcessing.Domain.Webhooks;

namespace RequestProcessing.Infrastructure.Persistence.Configuration.Application;

public sealed class WebhookRequestLogsConfiguration : IEntityTypeConfiguration<WebhookRequestLogs>
{
    public void Configure(EntityTypeBuilder<WebhookRequestLogs> builder)
    {
        builder.ToTable("WebhookRequestLogs");

        builder.HasKey(log => log.Id);
        builder.Property(log => log.Id).ValueGeneratedOnAdd();

        builder.Property(log => log.ReferenceNo).IsRequired();
        builder.HasIndex(log => log.ReferenceNo);

        builder.Property(log => log.IncomingData)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(log => log.Message)
            .HasMaxLength(1000);

        builder.Property(log => log.Status).IsRequired();
        builder.Property(log => log.TotalRetries).IsRequired();
        builder.Property(log => log.CompletedRetries).IsRequired();
        builder.Property(log => log.SystemId).IsRequired();
        builder.Property(log => log.DeviceId).IsRequired();

        builder.HasMany(log => log.DeliveryAttempts)
            .WithOne(attempt => attempt.WebhookRequestLog)
            .HasForeignKey(attempt => attempt.FKWebhookRequestLogPKId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
