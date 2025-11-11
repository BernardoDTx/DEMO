using System.Text.Json;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Ditto.Client.Entities.DittoEntity;

public interface IDittoClient<THttpClient>
{
    Task<IVoidOperationResult> DeleteThingByIdAsync(string thingId);

    Task<IVoidOperationResult> PutThingAsync(DittoDevice dittoDevice);
        
    Task<IOperationResult<DittoDevice>> GetThingByIdAsync(string thingId);

    Task<IOperationResult<List<DittoDevice>>> GetThingsSearchAsync(string searchParams);

    Task<IOperationResult<SearchThingResult<TDittoThing>>> GetThingsSearchAsync<TDittoThing>(string searchParams);

    Task<IOperationResult<DittoPolicy>> GetPolicyByIdAsync(string policyId);

    Task<IOperationResult<List<string>>> GetConnectionsAsync();

    Task<IVoidOperationResult> PostCommandAsync(string thingId, string commandAlias, object commandData, int timeout = 5);

    Task<IVoidOperationResult> PatchThingPropertyAsync(string thingId, string propertyPath, object propertyValue);
}