using System.ComponentModel;

namespace R2UT.IoT.Manager.Entities.Handlers.Enums;

public enum SearchOperationPredicate
{
    [Description("eq")]
    Equal,
    [Description("in")]
    In
}
