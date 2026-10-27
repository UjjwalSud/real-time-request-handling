using Microsoft.EntityFrameworkCore;
using RequestProcessing.Domain.Webhooks;

namespace RequestProcessing.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<WebhookRequestLogs> WebhookRequestLogs => Set<WebhookRequestLogs>();

    public DbSet<WebhookDeliveryAttempts> WebhookDeliveryAttempts => Set<WebhookDeliveryAttempts>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly,
            type => type.Namespace == "RequestProcessing.Infrastructure.Persistence.Configuration.Application");

        base.OnModelCreating(modelBuilder);
    }
}
