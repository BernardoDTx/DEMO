using Microsoft.EntityFrameworkCore;
using R2UT.SparkplugNet.Core.Data;

namespace R2UT.IoT.Ingestor.Entities.Data;

public class IngestorDbContext(DbContextOptions<IngestorDbContext> options) : DbContext(options)
{
   public virtual DbSet<DeviceMetricMap> DeviceMetricMaps { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(IngestorDbContext).Assembly);

        base.OnModelCreating(builder);
    }
}

//dotnet ef migrations add InitialCreate