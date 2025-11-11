using DAE.Authentication.Client.CheckPermissions;
using DAE.IoT.Ditto.Client.Entities.DittoEntity;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Primitives;
using R2UT.IoT.Manager.Entities.CachedObjects.Ditto;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class SendCommandsHandler
(
    ILogger<SendCommandsHandler> logger,
    IHttpContextAccessor httpContextAccessor,
    FetchDevicesHandler fetchDevicesHandler,
    CommandValidationHandler commandsHandler
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    private const string _location = $"{nameof(SendCommandsHandler)}.{nameof(SendAsync)}";
    private readonly FetchDevicesHandler _fetchDevicesHandler = fetchDevicesHandler;
    private readonly CommandValidationHandler _commandsHandler = commandsHandler;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var commandHandlerType = GetFromContext<CommandsHandlerType>(CommandsHandlerTypeKey);
        var dittoService = await GetDittoServiceAsync();
        Task<(IOperationResult<List<DittoDevice>>, List<CommandRequestBody>)> getDevicesTask = _fetchDevicesHandler.GetDevicesByCommandHandlerTypeAsync(commandHandlerType, dittoService);
        var getResourcesTask = GetResourcesPermissionsAsync();

        await Task.WhenAll(getDevicesTask, getResourcesTask);

        var devicesOp = getDevicesTask.Result;
        var resourcesOp = getResourcesTask.Result;
        var commands = devicesOp.Item2;

        if (resourcesOp.HasErrors)
            return Forbidden();

        VoidOperationResult result = new();

        result.AddErrorsFrom(devicesOp.Item1);

        if (result.HasErrors)
            return Error(result.Errors);

        List<CommandRequestBody> validCommands = [];

        foreach (var command in commands)
        {
            var validCommand = _commandsHandler.ValidateCommands(result, resourcesOp.Result, devicesOp.Item1.Result, command);

            if (validCommand == null)
                continue;

            validCommands.Add(validCommand);
        }

        bool shouldExecuteCommands = EvaluateSendCommandsDecision(commands.Count, validCommands.Count);

        if (shouldExecuteCommands)
        {
            Task.Run(() => ExecuteCommandsAsync(validCommands, dittoService)); //fire and forget
        }

        if (result.HasErrors)
            return Error(result.Errors);

        return Accepted();
    }

    private bool EvaluateSendCommandsDecision(int commandsCount, int validCommandsCount)
    {
        bool executeOnlyIfAllCommandsAreValid = false;
        bool allCommandsAreValid = validCommandsCount == commandsCount;

        if (allCommandsAreValid)
            return true;

        bool existsExecuteOnlyIfAllCommandsValid = _httpContextAccessor.HttpContext!.Request.Query
            .TryGetValue(ExecuteOnlyIfAllCommandsValidKey, out StringValues executeOnlyIfAllCommandsValideQueryParam);

        if (existsExecuteOnlyIfAllCommandsValid)
        {
            executeOnlyIfAllCommandsAreValid = bool.TryParse(executeOnlyIfAllCommandsValideQueryParam.ToString(), out bool resultBool) && resultBool;
        }

        return !executeOnlyIfAllCommandsAreValid;
    }

    private async Task ExecuteCommandsAsync(List<CommandRequestBody> commands, IDittoClient<DittoProxy> dittoService)
    {
        VoidOperationResult result = new();

        if (commands.Count == 0)
        {
            _logger.LogWarning($"{_location}- No commands to execute.");

            return;
        }

        _logger.LogInformation($"{_location}- Executing {commands.Count} commands.");

        foreach (var command in commands)
        {
            result
                .AddErrorsFrom(await dittoService
                .PostCommandAsync(command.ThingId, command.MetricId, new { command.Value }, 0));
        }

        if (result.HasErrors)
        {
            _logger.LogWarning($"{_location}- Some commands failed to execute. Errors: {string.
                Join("\n ", result.Errors.Select(e => e.PublicDescription.IfIsNullOrEmptyThen(e.PrivateDescription)))}");
        }
        else
        {
            _logger.LogInformation($"{_location}- All commands accepted successfully.");
        }
    }

    private async Task<IOperationResult<List<string>>> GetResourcesPermissionsAsync()
    {
        var opResult = new OperationResult<List<string>>();

        if (CheckIfSuperAdminOrIoTManager()) return opResult;

        var permissions = GetFromContext<PermissionRequest>(PermissionsKey);

        var permissionsOp = await GetUserPermissionsByResourceIdAsync(permissions);

        opResult.AddErrorsFrom(permissionsOp);

        if (opResult.HasErrors) return opResult;

        var resources = permissionsOp.Result!.ResourceIds?.ToList() ?? [];

        return opResult.SetValue(resources);
    }
}