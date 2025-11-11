using DTx.Base.Common.Misc;
using R2UT.IoT.Manager.Entities.Common;
using System.Net;
using System.Text.Json;

namespace R2UT.IoT.Manager.Entities.Handlers;

public class GetActionsInfoHandler
(
    ILogger<GetActionsInfoHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler(logger, httpContextAccessor)
{
    private const string _location = $"{nameof(GetActionsInfoHandler)}.{nameof(SendAsync)}";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var response = await base.SendAsync(request, token);

        if (!response.IsSuccessStatusCode)
        {
            return response;
        }

        var metrics = _httpContextAccessor.HttpContext?.Items[ActionsInfoKey] as List<ThingMetric>;
        if (metrics == null)
        {
            return Ok<List<ThingMetric>>([]);
        }

        var metricName = _httpContextAccessor.HttpContext!.Request.Query[MetricNameQueryKey].ToString();

        Func<ThingMetric, bool> predicate = metricName.IsNullOrEmpty()
            ? m => m.IsCommand == true
            : m => m.IsCommand == true && m.Name.Equals(metricName, StringComparison.InvariantCultureIgnoreCase);

        try
        {
            List<DeviceActionInfo> actions = BuildDeviceActionInfos(metrics, predicate);

            return Ok(actions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Location} - An error occurred while processing the request: {Message}", _location, ex.Message);

            return Error(HttpStatusCode.InternalServerError, "An error occurred while processing the request.", ex.Message, _location);
        }
    }

    private static List<DeviceActionInfo> BuildDeviceActionInfos(List<ThingMetric> metrics, Func<ThingMetric, bool> predicate) =>
        [.. metrics
            .Where(predicate)
            .Select((metric, index) =>
            {
                var options = BuildOptions(metric);
                var fieldType = options.Any()
                    ? (int)FieldType.Dropdown
                    : MapFieldType(metric.DataType?.ToString());

                var validationRules = BuildValidationRules(metric);

                DeviceActionInfo deviceActionInfo = new()
                {
                    Alias = metric.MetricId?.ToString(),
                    Name = $"{metric.Name}",
                    Description = $"Allows changing the value of {metric.Name}.",
                    Category = DeviceCommandCategory,
                    Parameters = new List<ActionParameterInfo>
                    {
                        new ActionParameterInfo
                        {
                            Key = ParameterValueKey,
                            Name = metric.Name,
                            FieldType = fieldType,
                            Required = true,
                            Notes = ValueNotes,
                            DefaultValue = null,
                            Validation = validationRules,
                            Options = options,
                            Order = index + 1
                        }
                    }
                };

                return deviceActionInfo;

            })
        ];

    private static int MapFieldType(string? dataType)
    {
        return dataType switch
        {
            BooleanDataType => (int)FieldType.Toggle,
            StringDataType => (int)FieldType.Text,
            FloatDataType or DoubleDataType or Int8DataType or UInt8DataType => (int)FieldType.Slider,
            _ => (int)FieldType.Text
        };
    }

    private static bool HasProp(dynamic metric, string key) => metric.ExtendedProps.ContainsKey(key);

    private static List<ValidationRuleInfo> BuildValidationRules(dynamic metric)
    {
        var rules = new List<ValidationRuleInfo>();

        if (metric?.ExtendedProps == null)
            return rules;

        // Range validation
        if (HasProp(metric, RangeMinKey) || HasProp(metric, RangeMaxKey))
        {
            rules.Add(new ValidationRuleInfo
            {
                Type = RangeValidationType,
                Params = new Dictionary<string, object?>
                {
                    { MinValueKey, HasProp(metric,RangeMinKey) ? metric.ExtendedProps[RangeMinKey] : null },
                    { MaxValueKey, HasProp(metric,RangeMaxKey) ? metric.ExtendedProps[RangeMaxKey] : null }
                }
            });
        }

        // Step validation (apenas numéricos)
        if (HasProp(metric, StepKey) &&
            new[] { FloatDataType, DoubleDataType, Int8DataType, UInt8DataType }.Contains((string)metric.DataType))
        {
            rules.Add(new ValidationRuleInfo
            {
                Type = StepKey,
                Params = new Dictionary<string, object?>
                {
                    { StepKey, metric.ExtendedProps[StepKey] }
                }
            });
        }

        // Regex validation (para String)
        if (HasProp(metric, RegexKey) && metric.DataType == StringDataType)
        {
            rules.Add(new ValidationRuleInfo
            {
                Type = RegexKey,
                Params = new Dictionary<string, object?>
                {
                    { RegexPatternKey, metric.ExtendedProps[RegexKey] }
                }
            });
        }

        // Length validation (para String)
        if ((HasProp(metric, MinimumLengthKey) || HasProp(metric, MaximumLengthKey)) && metric.DataType == StringDataType)
        {
            rules.Add(new ValidationRuleInfo
            {
                Type = LengthValidationType,
                Params = new Dictionary<string, object?>
                {
                    { MinimumLengthKey, HasProp(metric,MinimumLengthKey) ? metric.ExtendedProps[MinimumLengthKey] : null },
                    { MaximumLengthKey, HasProp(metric,MaximumLengthKey) ? metric.ExtendedProps[MaximumLengthKey] : null }
                }
            });
        }

        return rules;
    }

    private static List<OptionInfo> BuildOptions(dynamic metric)
    {
        var options = new List<OptionInfo>();

        if (metric?.ExtendedProps == null || !HasProp(metric, LabelsKey))
            return options;

        var labelsWrapper = metric.ExtendedProps[LabelsKey];

        if (labelsWrapper is JsonElement labelsElement && labelsElement.ValueKind == JsonValueKind.Object)
        {
            if (labelsElement.TryGetProperty(ParameterValueKey, out JsonElement valueElement) &&
                valueElement.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty option in valueElement.EnumerateObject())
                {
                    if (option.Value.TryGetProperty(ParameterValueKey, out JsonElement optionValue))
                    {
                        options.Add(new OptionInfo
                        {
                            Text = option.Name,
                            Value = optionValue.ToString()
                        });
                    }
                }
            }
        }

        return options;
    }
}