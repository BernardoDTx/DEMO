namespace R2UT.IoT.Manager.Entities.Common;

public class DittoReferences
{
    public const string THING_ID = "thingId";
    public const string RESOURCE_ID = "attributes/resource/id";
    public const string PARENT_ID = "attributes/references/parentId";
    public const string GROUP = "attributes/references/group";
    public const string NODE = "attributes/references/node";

    public static Dictionary<string, int> PriorityReferences = new Dictionary<string, int>
    {
        { RESOURCE_ID, 4 },
        { THING_ID, 3 },
        { PARENT_ID, 2 },
        { NODE, 2 },
        { GROUP, 1 }
    };
}
