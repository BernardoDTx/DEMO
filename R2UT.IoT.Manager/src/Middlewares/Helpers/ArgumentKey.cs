namespace R2UT.IoT.Manager.Middlewares.Helpers;

public struct HttpKeys
{
    //ContextKeys
    public const string IsSuperAdminOrIoTManagerKey = "IsSuperAdminOrIoTManager";
    public const string ExtractedCommandsKey = "ExtractedCommands";
    public const string CommandsHandlerTypeKey = nameof(CommandsHandlerTypeKey);

    //General constants
    public const string JsonContentTypeKey = "application/json";
    public const string HealthCheckEndpointKey = "/healthz";
    public const string CurrentUserKey = "CurrentUser";

    //http methods
    public const string HttpMethodGETKey = "GET";
    public const string HttpMethodPATCHKey = "PATCH";

    //http headers
    public const string Scheme = "Bearer";

    //http query parameters
    public const string AzpClaimKey = "azp";
    public const string ServiceAccountPrefix = "service-account-";
    public const string PreferredUsernameClaimKey = "preferred_username";
    public const string RealmAccessClaimKey = "realm_access";
    public const string ExecuteOnlyIfAllCommandsValidKey = "executeOnlyIfAllCommandsAreValid";
}

public struct Placeholders
{
    //placeholder names
    public const string ThingIdKey = "thingId";
    public const string TenantAliasKey = "alias";
    public const string TemplatePlaceholderNameAndValuesKey = "TemplatePlaceholderNameAndValues";
}

public struct ScopeActions
{
    //scope actions
    public const string ReadKey = "read";
    public const string WriteKey = "write";
    public const string UpdateKey = "update";
    public const string CommandsKey = "command";
}

public struct Timeseries
{
    //Timeseries namespaces
    public const string TimeseriesNamespaceHistory = "history";
    public const string TimeseriesNamespaceMeanPerDay = "mean_per_day";

    //Timeseries query parameters
    public const string FromKey = "from";
    public const string ToKey = "to";
    public const string NameKey = "name";
    public const string SortKey = "sort";
    public const string LimitKey = "limit";

    //Timeseries aggregation and resourceTypes
    public const string WindowKey = "window";
    public const string PrecisionKey = "precision";
    public const string IsWeightedOperationKey = "weighted";
    public const string AggregationKey = "aggregation";
    public const string DeviceResourceTypeKey = "devices";
    public const string AssetGroupPlaceholderKey = "assetGroup";
    public const string AssetGroupUriIdentifierKey = "asset-groups";
    public const string AssetgroupsResourceTypeKey = "asset-groups";
}

public struct PermissionTokens
{
    //permissions strings
    public const string DotKey = ".";
    public const string SlashKey = "/";
    public const string IdKey = "id";
    public const string UriKey = "uri";
    public const string HashtagKey = "#";
    public const string NodeKey = "node";
    public const string GroupKey = "group";
    public const string ParentIdKey = "parentId";
    public const string PermissionsKey = "Permissions";
    public const string SuperadminRole = "superadmin";
    public const string IoTManagerUserRole = "iot-manager-user";
    public const string BranchDeviceKey = "branch" + HashtagKey + "device";
    public const string DeviceKey = "device";
    public const string DevicesDotCommandsScopeKey = DeviceResourceTypeKey + DotKey + CommandsKey;
}

public struct RequestMessages
{
    //Request error messages
    public const string InvalidRequestMessageKey = "Invalid request. Please check the request body.";
    public const string AccessForbiddenMessageKey = "User does not have permission to handle this request.";
    public const string InternalServerErrorKey = "Internal server error. Please try again later.";
    public const string SomethingWentWrongKey = "Something went wrong. Please try again later.";
    public const string DeviceNotFoundErrorMessage = "Device not found.";
    public const string BadRequestMessage = "Bad Request.";
}

public struct DittoSearchRequestKeys
{
    public const int MaxBatchSize = 200;
    public const string FetchDevicesFieldsAttrsFeatures = "&fields=thingId,attributes/resource/id,features/metrics/properties,attributes/digitalTwin";
    public static List<string> ThingsAllowedFieldsList = new List<string> { "thingId", "attributes/properties", "attributes/digitalTwin", "attributes/resource", "attributes/references/group" };
    public static string ThingsAllowedFieldsExpression = "thingId,attributes/properties,attributes/resource,attributes/references/group";
    public const string MetricsFields = "?fields=features/metrics/properties";
    public const string MetricsEndpointPathKey = "/metrics";
    public const string SetCommandKey = "set";
    public const string FilterParameter = "filter";
    public const string FieldsParameter = "fields";
    public const string NamespaceKey = "namespaces";
    public const string OptionKey = "option";
    public const string ConditionKey = "condition";
    public const string RestrictFieldsQueryParameter = "restrictFields";
    public const string ResourceAttributeFilter = "in(attributes/resource/id";
    public const string CountUrlSegment = "/count";
    public const string AndOperator = "and";
}

public struct RealTimeUpdatesKeys
{
    public const string DeviceControlMetricName = "Device Control";
    public const string EventStreamMediaType = "text/event-stream";
    public const string DataUpdateEventType = "DDATA";
    public const string DataDeathEventType = "DDEATH";
    public const string MergeTopicIdentification = "/things/twin/events/merged";
    public const string DataBirthEventType = "DBIRTH";
    public const string ModifiedTopicIdentification = "/things/twin/events/modified";
    public const string TopicKey = "topic";
    public const string PathKey = "path";
    public const string MetricsPathKey = "/features/metrics";
    public const string ValueKey = "value";
    public const string PropertiesKey = "properties";
    public const string SSEQueryParameter = "?ids={0}&fields=thingId,_context/topic,_context/path,_context/value";
    public const string ContextPropertyName = "_context";
    public const string KeepAliveMessage = "keep-alive";
}

public struct ActionsInfoKeys
{
    public const string MetricNameQueryKey = "metricName";
    public const string ActionsInfoKey = "ActionsInfo";
    public const string DeviceCommandCategory = "DeviceCommand";
    public const string BooleanDataType = "Boolean";
    public const string StringDataType = "String";
    public const string ValueNotes = "Alias is ephemeral and can change over time.";
    public const string ParameterValueKey = "value";
    public const string FloatDataType = "Float";
    public const string DoubleDataType = "Double";
    public const string Int8DataType = "Int8";
    public const string UInt8DataType = "UInt8";
    public const string RangeMinKey = "range_min";
    public const string RangeMaxKey = "range_max";
    public const string RegexKey = "regex";
    public const string StepKey = "step";
    public const string RangeValidationType = "range";
    public const string MinValueKey = "minValue";
    public const string MaxValueKey = "maxValue";
    public const string RegexPatternKey = "pattern";
    public const string MaximumLengthKey = "maxLength";
    public const string MinimumLengthKey = "minLength";
    public const string LengthValidationType = "length";
    public const string LabelsKey = "labels";
}

public struct ThingKeys
{
    public const string ThingSeparatorKey = ":";
}
