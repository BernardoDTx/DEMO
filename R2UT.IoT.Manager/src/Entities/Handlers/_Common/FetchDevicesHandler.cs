using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class FetchDevicesHandler
(
    ILogger<FetchDevicesHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    private const string _location = $"{nameof(FetchDevicesHandler)}.{nameof(SendAsync)}";

    internal async Task<(IOperationResult<List<DittoDevice>>, List<CommandRequestBody>)> GetDevicesByCommandHandlerTypeAsync(CommandsHandlerType commandHandlerType, IDittoClient<DittoProxy> dittoService)
    {
        return commandHandlerType.Equals(CommandsHandlerType.BulkCommandHandler)
            ? await FetchDevicesInBulkAsync()
            : await FetchDevicesByCommandHandlerTypeAsync();
    }

    private async Task<(IOperationResult<List<DittoDevice>>, List<CommandRequestBody>)> FetchDevicesInBulkAsync()
    {
        OperationResult<List<DittoDevice>> operationResult = new();
        List<CommandRequestBody> commands = [];

        var bulkCommands = GetFromContext<BulkCommandRequestBody>(ExtractedCommandsKey);
        if (bulkCommands == null)
        {
            operationResult.AddError(Failure(_location, InvalidRequestMessageKey));

            return (operationResult, commands);
        }

        IDittoClient<DittoProxy> dittoService = await GetDittoServiceAsync();
        string searchParams = GenerateSearchParams(bulkCommands, GetCurrentTenant().Alias);
        var dittoSearchOpResult = await dittoService.GetThingsSearchAsync<DittoDevice>(searchParams);

        if (dittoSearchOpResult.HasErrors)
        {
            operationResult.AddErrorsFrom(dittoSearchOpResult);
            _logger.LogWarning($"{_location}- Error getting devices: {string.Join("\n ", dittoSearchOpResult.Errors
                .Select(e => e.PrivateDescription.IfIsNullOrEmptyThen(e.PublicDescription)))}");

            return (operationResult, commands);
        }

        List<DittoDevice> items = [];
        items.AddRange(dittoSearchOpResult.Result?.Items ?? []);
        string cursor = dittoSearchOpResult.Result!.Cursor!;

        while (dittoSearchOpResult.Result!.NextPageOffset >= 1 && !cursor.IsNullOrEmpty())
        {
            var pageOpResult = await FetchNextPageAsync(dittoService, searchParams, cursor);

            if (pageOpResult.HasErrors)
            {
                _logger.LogWarning($"{_location}- Error getting devices: {string.Join("\n ", pageOpResult.Errors
                    .Select(e => e.PrivateDescription.IfIsNullOrEmptyThen(e.PublicDescription)))}");

                return (operationResult.AddErrorsFrom(pageOpResult), commands);
            }

            items.AddRange(pageOpResult.Result?.Items ?? []);
            cursor = pageOpResult.Result!.Cursor!;
        }

        commands = GenerateCommandRequests(bulkCommands, items);

        if (commands.Count == 0)
        {
            _logger.LogError($"{_location}- No commands found for devices. No properties matched the name {bulkCommands.Name} in {items.Count} devices.");

            operationResult.AddError(Failure(_location, $"No properties matched the name {bulkCommands.Name} in {items.Count} devices."));

            return (operationResult, commands);
        }

        return (operationResult.SetValue(items), commands);
    }

    private async Task<(IOperationResult<List<DittoDevice>>, List<CommandRequestBody>)> FetchDevicesByCommandHandlerTypeAsync()
    {
        List<DittoDevice> devices = [];
        List<CommandRequestBody> commands = [];
        OperationResult<List<DittoDevice>> operationResult = new();

        var body = GetFromContext<CommandRequestList>(ExtractedCommandsKey);
        if (body == null || body.Commands.Count == 0)
        {
            operationResult.AddError(Failure(_location, InvalidRequestMessageKey));

            return (operationResult, commands);
        }

        commands = body.Commands;
        var thingIds = commands.Select(c => c.ThingId).Distinct().ToList();

        var chunkTasks = new List<Task<IOperationResult<SearchThingResult<DittoDevice>>>>();
        IDittoClient<DittoProxy> dittoService = await GetDittoServiceAsync();

        for (int i = 0; i < thingIds.Count; i += MaxBatchSize)
        {
            var chunk = thingIds.Skip(i).Take(MaxBatchSize).ToList();
            var filter = string.Join(",", chunk.Select(id => $"'{id}'"));
            string searchParams = GenerateThingIdFilter(filter, GetCurrentTenant().Alias);

            chunkTasks.Add(dittoService.GetThingsSearchAsync<DittoDevice>(searchParams));
        }

        var chunkResults = await Task.WhenAll(chunkTasks);
        foreach (var chunkResult in chunkResults)
        {
            if (chunkResult.HasErrors)
            {
                operationResult.AddErrorsFrom(chunkResult);

                _logger.LogWarning($"{_location}- Error getting devices: {string.Join("\n ", chunkResult.Errors
                    .Select(e => e.PrivateDescription.IfIsNullOrEmptyThen(e.PublicDescription)))}");

                continue;
            }

            devices.AddRange(chunkResult.Result?.Items ?? []);
        }

        if (devices.Count == 0)
        {
            _logger.LogError($"{_location}- No devices found for the given thing IDs.");

            operationResult.AddError(NotFound(_location, DeviceNotFoundErrorMessage));
        }

        return (operationResult.SetValue(devices), commands);
    }

    private static async Task<IOperationResult<SearchThingResult<DittoDevice>>> FetchNextPageAsync(IDittoClient<DittoProxy> dittoService, string searchParams, string cursor)
    {
        var searchParamsWithCursor = searchParams + $"&cursor={cursor}";

        return await dittoService.GetThingsSearchAsync<DittoDevice>(searchParamsWithCursor);
    }

    private static string GenerateThingIdFilter(string filter, string tenantAlias)
        => $"filter=in(thingId,{filter})&option=size({MaxBatchSize}){FetchDevicesFieldsAttrsFeatures}&namespaces={tenantAlias}";

    private static string GenerateSearchParams(BulkCommandRequestBody bulkCommands, string tenantAlias)
        => $"filter=eq({bulkCommands.PropPath},'{bulkCommands.PropValue}')&option=size({MaxBatchSize}){FetchDevicesFieldsAttrsFeatures}&namespaces={tenantAlias}";

    private static List<CommandRequestBody> GenerateCommandRequests(BulkCommandRequestBody bulkCommands, List<DittoDevice> items)=> [.. items
        .SelectMany(d => d.Features?.Metrics?.Properties
            .Where(p => p.Value.Name == bulkCommands.Name)
            .Select(p => new CommandRequestBody(d.ThingId, bulkCommands.Name, p.Value.Alias?.ToString(), bulkCommands.Value))
            ?? [])];

}