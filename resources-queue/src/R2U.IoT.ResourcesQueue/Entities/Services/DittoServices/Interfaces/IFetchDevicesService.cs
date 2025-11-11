using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.OperationResultBase;

namespace R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;

public interface IFetchDevicesService
{
    IAsyncEnumerable<IOperationResult<SearchThingResult<DittoDevice>>> ExecuteAsync(string searchQuery, int maxRecordsPerRequest = 200);
}
