using DTx.Base.Common.Misc;
using R2U.IoT.ResourcesQueue.Constants;
using DTx.Base.Common.OperationResultBase;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using R2U.IoT.ResourcesQueue.Entities.Services.DittoServices.Interfaces;

namespace R2U.IoT.ResourcesQueue.Entities.Services.DittoServices;

public class FetchDevicesService(IDittoClient<DittoSuperAdminClient> dittoClient) : IFetchDevicesService
{
    private readonly IDittoClient<DittoSuperAdminClient> _dittoClient = dittoClient;

    public async IAsyncEnumerable<IOperationResult<SearchThingResult<DittoDevice>>> ExecuteAsync(string searchQuery, int maxRecordsPerRequest = 200)
    {
        bool hasNextPage = true;
        string? cursor = null;
        while (hasNextPage)
        {
            string cursorParam = cursor.IsNullOrEmpty()
               ? $"&option=size({maxRecordsPerRequest})"
               : $"&option=cursor({cursor}),size({maxRecordsPerRequest})";

            var getUnresponsiveDevices = await _dittoClient.GetThingsSearchAsync<DittoDevice>(searchQuery + cursorParam);

            if (getUnresponsiveDevices.HasErrors)
                break;

            int nextPage = getUnresponsiveDevices.Result!.NextPageOffset;
            cursor = getUnresponsiveDevices.Result.Cursor;
            hasNextPage = nextPage > 0;

            yield return getUnresponsiveDevices;

            if (nextPage <= 0 || string.IsNullOrEmpty(cursor))
                break;
        }
    }
}