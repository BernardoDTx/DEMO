using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using R2UT.SparkplugNet.Core.Data;

namespace R2UT.IoT.Ingestor.Entities.Data.DbMaps;

internal class DeviceMetricMapDbMap : IEntityTypeConfiguration<DeviceMetricMap>
{
    public void Configure(EntityTypeBuilder<DeviceMetricMap> builder)
    {
        builder.ToTable("DeviceMetricMap")
            .HasKey(x => new { x.ThingId, x.Alias, x.Name });

        builder.Property(x => x.Name)
          .HasColumnName("Name")
          .HasColumnType("varchar")
          .HasMaxLength(255)
          .IsRequired();

        builder.HasIndex(x => new { x.ThingId, x.Alias, x.Name }) //Used as primaryKey
          .IsUnique();

        builder.HasIndex(x => new { x.ThingId, x.Alias }) //Used on DData
          .IsUnique();

        builder.HasIndex(x => new { x.ThingId }); //Used on DDeath

        builder.Property(x => x.ThingId)
          .HasColumnName("ThingId")
          .HasColumnType("varchar")
          .HasMaxLength(500)
          .IsRequired();

        builder.Property(x => x.PhysicalDeviceName)
          .HasColumnName("PhysicalDeviceName")
          .HasColumnType("varchar")
          .HasMaxLength(255)
          .HasDefaultValue(null)
          .IsRequired(false);

        builder.Property(x => x.Alias)
          .HasColumnName("Alias")
          .IsRequired();
    }
}
