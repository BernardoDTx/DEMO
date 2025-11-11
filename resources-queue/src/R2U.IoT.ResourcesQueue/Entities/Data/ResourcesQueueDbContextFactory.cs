using Microsoft.EntityFrameworkCore;

namespace R2U.IoT.ResourcesQueue.Entities.Data;

public class ResourcesQueueDbContextFactory : DTx.Base.Infrastructure.Common.IDbContextFactory<ResourcesQueueDbContext>
{
    private readonly string _connectionString;

    public ResourcesQueueDbContextFactory(string connectionString)
    {
        _connectionString = connectionString;
        DbContext = CreateDbContext();
    }

    public ResourcesQueueDbContext DbContext { get; }

    public ResourcesQueueDbContext CreateDbContext()
    {        
        var options = new DbContextOptionsBuilder<ResourcesQueueDbContext>()
        .UseNpgsql(_connectionString).Options;
        
        return new ResourcesQueueDbContext(options);
    }
}