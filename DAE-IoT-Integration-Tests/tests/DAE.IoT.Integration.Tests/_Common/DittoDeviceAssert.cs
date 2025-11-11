using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;

namespace DAE.IoT.Integration.Tests.Common;

public class DittoDeviceAssert
{
    public static void AssertDittoDevice(
        DittoDevice device,
        string thingId,
        bool isSuperadminOrIotManager,
        bool ignoreFieldsValidator = false,
        string? policyId = null,
        bool fieldsFilter = false
    )
    {
        Assert.NotNull(device);
        Assert.Equal(device.ThingId, thingId);
        Assert.NotNull(device.Attributes);
        if (!fieldsFilter)
        {
            Assert.NotNull(device.Attributes.Properties);
        }
        else
        {
            Assert.Null(device.Attributes.Properties);
        }
        Assert.NotNull(device.Attributes.Resource);
        Assert.NotNull(device.Attributes.References);
        Assert.NotNull(device.Attributes.References.Group);

        bool allowedPropertiesFiltered = !isSuperadminOrIotManager || ignoreFieldsValidator;

        if (allowedPropertiesFiltered)
        {
            Assert.Null(device.PolicyId);
            Assert.Null(device.Attributes.Protocol);
            Assert.Null(device.Attributes.ReferenceKeys);
            Assert.Null(device.Features);
            Assert.Null(device.Attributes.References.ParentId);
        }
        else
        {
            Assert.Equal(device.PolicyId, policyId);
            Assert.NotNull(device.Attributes.Protocol);
            Assert.NotNull(device.Attributes.References.ParentId);
        }
    }
}