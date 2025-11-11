using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.Handlers.Common;

public class CommandValidationHandler
(
    ILogger<CommandValidationHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler(logger, httpContextAccessor)
{
    private const string _location = $"{nameof(CommandValidationHandler)}.{nameof(ValidateCommands)}";

    internal CommandRequestBody? ValidateCommands(IVoidOperationResult result, List<string>? resourceIds, List<DittoDevice>? devices, CommandRequestBody command)
    {
        var device = devices?.FirstOrDefault(d => d.ThingId == command.ThingId);
        if (device == null)
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} not found in Ditto. Returning 404.");

            result.AddNotFoundError(_location, $"Device {command.ThingId} not found in Ditto. Returning 404.");

            return null;
        }

        if (!CheckIfSuperAdminOrIoTManager())
        {
            var resource = resourceIds!.FirstOrDefault(r => r == device.Attributes.Resource.Id);
            if (resource == null)
            {
                _logger.LogWarning($"{_location}- Device {command.ThingId} does not have permission to handle this request. Returning 403.");
                result
                     .AddError(DTx.Base.Common.ErrorHandler.Error
                     .Forbidden(_location, AccessForbiddenMessageKey));

                return null;
            }
        }

        Dictionary<string, DittoFeatureProperty>? properties = device.Features?.Metrics?.Properties;
        if (properties == null || properties.Count == 0)
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} does not have any properties. Returning 404.");

            result.AddNotFoundError(_location, $"No properties found for device {command.ThingId}.");

            return null;
        }

        DittoFeatureProperty? property = null;
        bool existsProperty = FindMatchingPropertyByName(command, properties, out property)
            || FindMatchingProperty(command, properties, out property);

        if (!existsProperty || property == null)
        {
            var prop = command.Name.IfIsNullOrEmptyThen(command.MetricId);
            _logger.LogWarning($"{_location}- Device {command.ThingId} does not have property {prop}. Returning 404.");

            result.AddNotFoundError(_location, $"Property {prop} not found in device {command.ThingId}.");

            return null;
        }

        if(string.IsNullOrEmpty(property.Alias?.ToString()))
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} does not have alias for property {command.Name}. Returning 404.");

            result.AddNotFoundError(_location, $"Alias not found for property {command.Name} in device {command.ThingId}.");

            return null;
        }

        DittoCommand? setCommand = null;
        var existsCommandSet = property!.Commands?.TryGetValue("set", out setCommand) ?? false;

        if (!existsCommandSet || setCommand == null)
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} does not have set command for property {command.Name}. Returning 404.");

            result.AddNotFoundError(_location, $"Set command not found for property {command.Name} in device {command.ThingId}.");

            return null;
        }

        string dataType = setCommand.Protocol.DataType;
        if (dataType.IsNullOrEmpty())
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} does not have data type for property {command.Name}.");

            return null;
        }

        bool isValidType = IsValidDataType(command, dataType!);
        if (command.Value == null || !isValidType)
        {
            _logger.LogWarning($"{_location}- Device {command.ThingId} has invalid data type for property {command.Name}. Returning 400.");

            result
                .AddError(DTx.Base.Common.ErrorHandler.Error
                .Validation($"Invalid data type for property {command.Name}. Expected {dataType}."));

            return null;
        }

        return command.MetricId.IsNullOrEmpty()
            ? command with { MetricId = property!.Alias!.ToString()! }
            : command;
    }

    private static bool FindMatchingPropertyByName(CommandRequestBody command, Dictionary<string, DittoFeatureProperty> properties, out DittoFeatureProperty? property)
    {
        property = null;
        return !string.IsNullOrEmpty(command.Name) && properties.TryGetValue(command.Name, out property);
    }

    private static bool IsValidDataType(CommandRequestBody command, string dataType)
    {
        //For Now we just use the following types
        return dataType!.ToLower() switch
        {
            "string" => command.Value is string,
            "text" => command.Value is string,
            "boolean" => bool.TryParse(command.Value?.ToString(), out _),
            "float" => float.TryParse(command.Value?.ToString(), out _),
            "double" => double.TryParse(command.Value?.ToString(), out _),
            "int8" => sbyte.TryParse(command.Value?.ToString(), out _),
            "int16" => short.TryParse(command.Value?.ToString(), out _),
            "int32" => int.TryParse(command.Value?.ToString(), out _),
            "int64" => long.TryParse(command.Value?.ToString(), out _),
            "uint8" => byte.TryParse(command.Value?.ToString(), out _),
            "uint16" => ushort.TryParse(command.Value?.ToString(), out _),
            "uint32" => uint.TryParse(command.Value?.ToString(), out _),
            "uint64" => ulong.TryParse(command.Value?.ToString(), out _),
            _ => false
        };
    }

    private static bool FindMatchingProperty(CommandRequestBody command, Dictionary<string, DittoFeatureProperty> properties, out DittoFeatureProperty? dittoFeatureProperty)
    {
        dittoFeatureProperty = properties.Values
            .Where(x =>
                !x.Name.IsNullOrEmpty() && x.Name!.Equals(command.Name, StringComparison.InvariantCultureIgnoreCase)
                || x.Alias.HasValue && x.Alias.Value.ToString().Equals(command.MetricId, StringComparison.InvariantCultureIgnoreCase))
            .FirstOrDefault();

        return dittoFeatureProperty != null;
    }
}
