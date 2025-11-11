using System.Reflection;
using R2UT.SparkplugNet.Core.Interfaces;
using Xunit.Sdk;

namespace DAE.IoT.Integration.Tests.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class CleanUpDeviceMetricMapDBAttribute() : BeforeAfterTestAttribute
{
    private readonly IKnownDeviceMetricsDatabase _knownDeviceMetricsDatabase = ServiceFactory.GetKnownDeviceMetricsDatabaseService();

    public override void Before(MethodInfo methodUnderTest)
    {
        _knownDeviceMetricsDatabase.ClearStorageAsync().GetAwaiter().GetResult();
    }

    public override void After(MethodInfo methodUnderTest)
    {
        _knownDeviceMetricsDatabase.ClearStorageAsync().GetAwaiter().GetResult();
    }
}