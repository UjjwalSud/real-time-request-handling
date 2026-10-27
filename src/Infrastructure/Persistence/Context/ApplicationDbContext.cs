using Microsoft.EntityFrameworkCore;

namespace RequestProcessing.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly,
            type => type.Namespace == "RequestProcessing.Infrastructure.Persistence.Configuration.Application");

        base.OnModelCreating(modelBuilder);
    }
}
