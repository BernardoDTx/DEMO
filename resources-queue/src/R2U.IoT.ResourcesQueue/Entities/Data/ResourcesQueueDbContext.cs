using DTx.Base.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;

namespace R2U.IoT.ResourcesQueue.Entities.Data;

public class ResourcesQueueDbContext : BaseDbContext
{
    public ResourcesQueueDbContext(DbContextOptions<ResourcesQueueDbContext> options)
        : base(options)
    {
        ChangeTracker.LazyLoadingEnabled = false;
    }

    public DbSet<QueueItem> Queue { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.EnableSensitiveDataLogging();
        optionsBuilder.LogTo(Console.WriteLine);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder
            .ApplyConfigurationsFromAssembly(typeof(ResourcesQueueDbContext).Assembly);

        ExcludeIneriherentTables(builder);
        base.OnModelCreating(builder);
    }
}