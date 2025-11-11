using System.Reflection;
using Xunit.Sdk;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;

namespace DAE.IoT.Integration.Tests.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class CleanUpInfluxDBAttribute : BeforeAfterTestAttribute
{
    private DeletePointsParams deleteParams = new DeletePointsParams
    (
        StartTime: DateTime.Parse("1970-01-01T00:00:00.000Z"),
        StopTime: DateTime.Now.AddYears(1),
        Predicate: "_measurement=\"history\""
    );

    private DeletePointsParams deleteParamsAggregated = new DeletePointsParams
    (
        StartTime: DateTime.Parse("1970-01-01T00:00:00.000Z"),
        StopTime: DateTime.Now.AddYears(1),
        Predicate: "_measurement=\"mean_per_day\""
    );
    private static IInfluxDBService _influxService = ServiceFactory.GetInfluxDBService();

    public override void Before(MethodInfo methodUnderTest)
    {
        _influxService.DeletePointsAsync(deleteParams).GetAwaiter().GetResult();
        _influxService.DeletePointsAsync(deleteParamsAggregated).GetAwaiter().GetResult();
    }

    public override void After(MethodInfo methodUnderTest)
    {
        _influxService.DeletePointsAsync(deleteParams).GetAwaiter().GetResult();
        _influxService.DeletePointsAsync(deleteParamsAggregated).GetAwaiter().GetResult();
    }
}