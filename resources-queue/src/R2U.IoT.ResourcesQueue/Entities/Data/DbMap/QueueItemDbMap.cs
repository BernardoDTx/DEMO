using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using R2U.IoT.ResourcesQueue.Entities.Data;
using DTx.Base.Common.Misc;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;
using DTx.Base.Infrastructure.Data.DbMap;

namespace R2U.IoT.ResourcesQueue.Data.DbMap;

internal class QueueItemDbMap : IEntityTypeConfiguration<QueueItem>
{
    public void Configure(EntityTypeBuilder<QueueItem> builder)
    {
        builder.ToTable("Queue")
            .HasKey(x => x.Id);

        builder.ConfigureBaseEntityDbMap();

        builder.HasIndex(x => x.ThingId);
        builder.HasIndex(x => x.Action);
        builder.HasIndex(x => x.ItemStatus);

        builder.Property(x => x.ThingId)
            .HasColumnName("ThingId")
            .HasColumnType("varchar(1000)")
            .IsRequired();

        builder.Property(x => x.Priority)
            .HasColumnName("Priority")
            .HasColumnType("varchar")
            .HasMaxLength(50)
            .HasConversion(x =>
                x.ToDescription(),
                x => x.DescriptionToEnum<PriorityLevel>())
            .IsRequired();

        builder.Property(x => x.JsonData)
            .HasColumnName("JsonData")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.ItemStatus)
            .HasColumnName("ItemStatus")
            .HasColumnType("varchar")
            .HasMaxLength(50)
            .HasConversion(x =>
                x.ToDescription(),
                x => x.DescriptionToEnum<ItemStatus>())
            .IsRequired();

        builder.Property(x => x.Action)
            .HasColumnName("Action")
            .HasColumnType("varchar")
            .HasMaxLength(50)
            .HasConversion(x =>
                x.ToDescription(),
                x => x.DescriptionToEnum<Actions>())
            .IsRequired();

        builder.Property(x => x.Retries)
            .HasColumnName("Retries")
            .HasColumnType("integer")
            .IsRequired()
            .HasDefaultValue(0);
    }
}