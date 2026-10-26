using Microsoft.EntityFrameworkCore;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public class OuterSystemDbContext : DbContext
{
    public const string DatabaseName = "OuterSystems";

    public OuterSystemDbContext(DbContextOptions<OuterSystemDbContext> options)
        : base(options)
    {
    }

    public DbSet<OuterSystemRecord> OuterSystems => Set<OuterSystemRecord>();

    public DbSet<OuterDeviceRecord> OuterDevices => Set<OuterDeviceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OuterSystemDbContext).Assembly,
            type => type.Namespace == "RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.Configuration");

        base.OnModelCreating(modelBuilder);
    }
}
