using DTx.Base.Domain.Common;
using R2U.IoT.ResourcesQueue.Entities.Data.Enums;

namespace R2U.IoT.ResourcesQueue.Entities.Data;

public class QueueItem : BaseEntity<Guid>
{
    public ItemStatus ItemStatus { get; set; }
    public Actions Action { get; set; }
    public string ThingId { get; set; } = string.Empty;
    public PriorityLevel Priority { get; set; }
    public string JsonData { get; set; } = "{}";

    public int Retries { get; set; } = 0;
}