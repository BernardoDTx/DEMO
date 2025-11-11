using System.ComponentModel;

namespace R2U.IoT.ResourcesQueue.Entities.Data.Enums;

public enum ConsistencyActions
{
    [Description("REBIRTH")]
    REBIRTH = 0,
    [Description("BIRTH")]
    BIRTH = 1
}