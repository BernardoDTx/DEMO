using DAE.Authentication.Common.Entities;
using DAE.IoT.Integration.Tests.Constants;

namespace DAE.IoT.Integration.Tests.Entities;

public class SeedResources
{
    private static readonly List<string> _scopes = new List<string> { Scopes.DevicesRead, Scopes.DevicesUpdate, Scopes.DevicesDelete, Scopes.DevicesCommand };
    private static readonly string _type = "device";
    private static readonly string _namespace = "dtx";
    private static readonly string _group = "dtx";
    private static readonly string _groupId = "5e7fc56d-73d5-47c4-bb71-760537725734";
    private static readonly string _tenantAlias = "dtx";
    private static readonly string _nodeName = "node1";

    public static Resource NodeResource()
    {     
        return GenerateDeviceResource(parentId: _groupId, parentName: _group);
    }

    public static Resource DeviceResource(string deviceName, string node, string? parentId)
    {
        return GenerateDeviceResource(deviceName, node , parentId, node);
    }

    public static Resource DeviceResourceTimeseries(string deviceName, string node, string? assetGroup = null)
    {
        return GenerateDeviceResource(deviceName, node, _groupId);
    }

    private static Resource GenerateDeviceResource(string? thingId = null, string? nodeName = null, string? parentId = null, string? parentName = null)
    {
        var id = Guid.NewGuid().ToString();
        var commonStr = $"{_tenantAlias}:{_group}";
        nodeName = nodeName ?? _nodeName;
        var assetGroup = _group;

        (var node, var device) = (thingId == null) ? 
            ($"{commonStr}:{nodeName}:{id[..8]}", null) : 
            ($"{nodeName}", thingId);

        var name = device ?? node;

        var resource = new Resource
        {
            Id = id,
            Name = name,
            DisplayName = name,
            Type = _type,
            Uris = BuildUris(node, device),
            Scopes = _scopes,
            ParentId = parentId,
            ParentName = parentName
        };

        return resource;
    }

    private static List<string> BuildUris(string node, string? device = null)
    {
        (var name, var parentName) = device == null ? (node, _group) : (device, node);

        var urisList = new List<string> 
        {   _namespace,
            $"{_tenantAlias}/{name}",
            $"{_namespace}/{name}",
            $"group/{_group}/{_namespace}",
            $"group/{_group}/{_namespace}/{name}",
            $"parentId/{parentName}/{_namespace}",
            $"parentId/{parentName}/{_namespace}/{name}"
        };

        if (device != null) {
            urisList.AddRange(new List<string> { 
                $"node/{node}/{_namespace}",
                $"node/{node}/{_namespace}/{device}",
            });
        }

        return urisList;
    }

    public static Resource AssetGroupResource(string assetGroup, string parentId, string parentName)
    {
        var resource = new Resource
        {
            Id = $"{Guid.NewGuid()}",
            Name = assetGroup,
            DisplayName = assetGroup,
            Type = "assetgroup",
            Uris = new List<string> { $"/asset-groups/{assetGroup}" },
            Scopes = new List<string> { Scopes.AssetGroupRead },
            ParentId = parentId,
            ParentName = parentName
        };
        return resource;
    }

    public static Resource ParentAssetGroupResource(string assetGroup)
    {
        var resource = new Resource
        {
            Id = $"{Guid.NewGuid()}",
            Name = assetGroup,
            DisplayName = assetGroup,
            Type = "assetgroup",
            Uris = new List<string> { $"/asset-groups/{assetGroup}" },
            Scopes = new List<string> { Scopes.AssetGroupRead },
            ParentId = null,
            ParentName = null
        };
        return resource;
    }
}