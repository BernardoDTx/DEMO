using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Manager.Client.Entities.DittoRouter;

public interface IDittoRouterClient<THttpClient>
{
    Task<IVoidOperationResult> SendCommandByThingIdAsync(string tenantId, SingleCommandRequestBody singleCommandRequestBody, string thingId);

    Task<IVoidOperationResult> SendCommandsAsync(string tenantId, CommandRequestList commandRequestList);

    Task<IVoidOperationResult> SendCommandsBulkAsync(string tenantId, BulkCommandRequestBody bulkCommandRequestBody);

    Task<IOperationResult<List<ThingCommand>>> GetThingCommandsByIdAsync(string tenantId, string thingId);

    Task<IOperationResult<List<ThingCommand>>> GetThingMetricsByIdAsync(string tenantId, string thingId);

    Task<IOperationResult<DittoDevice>> GetThingByIdAsync(string tenantId, string thingId);

    Task<IOperationResult<DittoAttributeProperty>> GetThingAttributesByIdAsync(string tenantId, string thingId);

    Task<IOperationResult<Dictionary<string, DittoFeature>>> GetThingFeaturesByIdAsync(string tenantId, string thingId);

    Task<IOperationResult<object>> GetThingByIdWithPathAsync(string tenantId, string thingId, string path);

    Task<IOperationResult<List<DittoDevice>>> GetThingsSearchAsync(string tenantId, string searchParams);

    Task<IOperationResult<List<DittoDevice>>> GetThingsSearchCountAsync(string tenantId, string searchParams);

    Task<IVoidOperationResult> CreateThingByIdAsync(string tenantId, DittoDevice device);

    Task<IVoidOperationResult> DeleteThingByIdAsync(string tenantId, string thingId);

    Task<IVoidOperationResult> UpdateThingByIdAsync(string tenantId, string thingId, string path, object value);
}