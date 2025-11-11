using System.Text.RegularExpressions;
using DAE.Authentication.Client.CheckPermissions;
using DAE.IoT.Ditto.Client.Entities.DittoEntity.Model;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using Microsoft.Extensions.Primitives;
using R2UT.IoT.Manager.Entities.CachedObjects.Tenants;
using R2UT.IoT.Manager.Entities.Common;

namespace R2UT.IoT.Manager.Entities.Handlers;

public partial class SearchHandler
(
    ILogger<SingleCommandHandler> logger,
    IHttpContextAccessor httpContextAccessor
)
    : BaseHandler
(
    logger,
    httpContextAccessor
)
{
    [GeneratedRegex(@"['""]([^'""]+)['""]")]
    private static partial Regex ValueRegexExtractor();

    [GeneratedRegex(@"eq\(([^,]+),['""]([^'""]+)['""]\)", RegexOptions.Compiled)]
    private static partial Regex EqualsRegexPattern();

    [GeneratedRegex(@"in\(\s*([a-zA-Z0-9_/]+)\s*,\s*(['""])([^'""]+)\2(\s*,\s*\2[^'""]+\2)*\s*\)", RegexOptions.Compiled)]
    private static partial Regex InRegexPattern();

    private static readonly Dictionary<string, Regex> PredicatesRegex = new Dictionary<string, Regex>
    {
         // ex: eq(attributes/resource/id,"id1")
        { SearchOperationPredicate.Equal.ToDescription(), EqualsRegexPattern() },

         // ex: in(attributes/resource/id,"id1","id2","idN")
        { SearchOperationPredicate.In.ToDescription(), InRegexPattern() }
    };

    private static readonly string[] CommonQueryParameters = { FieldsParameter, FilterParameter, RestrictFieldsQueryParameter };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var query = _httpContextAccessor.HttpContext!.Request.Query;
        var formData = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>(NamespaceKey, GetCurrentTenant().Alias)
        };

        if (query.TryGetValue(FilterParameter, out StringValues filter))
            formData.Add(new KeyValuePair<string, string>(FilterParameter, filter.ToString()));

        bool isCountRequest = _httpContextAccessor.HttpContext.Request.Path.Value
            .EndsWith(CountUrlSegment, StringComparison.InvariantCultureIgnoreCase);

        var isSuperAdminOrIoTManager = CheckIfSuperAdminOrIoTManager();

        if (!isCountRequest)
        {
            var fieldsExpression = FieldsValidator.ValidateRequestFields(query, isSuperAdminOrIoTManager);

            if (!string.IsNullOrEmpty(fieldsExpression))
            {
                formData.Add(new KeyValuePair<string, string>(FieldsParameter, fieldsExpression));
            }

            var options = query.Keys.Where(x => !CommonQueryParameters.Contains(x)).ToList();
            if (options.Any())
            {
                var optionsString = string.Join(",", options.Select(x => query[x]));

                formData.Add(new KeyValuePair<string, string>(OptionKey, optionsString));
            }
        }

        if (!isSuperAdminOrIoTManager)
        {
            var resources = await GetAllowedResourceIdsAsync(query[FilterParameter]);
            if (!(resources.Result?.ResourceIds?.Any() ?? false))
            {
                return isCountRequest
                    ? Ok(0)
                    : Ok(new SearchThingResult<object>(-1, null, []));
            }

            var resourcesCondition = $"{ResourceAttributeFilter},\"{string.Join("\",\"", resources.Result!.ResourceIds)}\")";
            if (isCountRequest)
                SetFilterForCount(formData, filter, resourcesCondition);
            else
                formData.Add(new KeyValuePair<string, string>(ConditionKey, resourcesCondition));
        }

        var postRequest = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            RequestUri = request.RequestUri,
            Content = new FormUrlEncodedContent(formData)
        };

        var response = await base.SendAsync(postRequest, token);

        return response.IsSuccessStatusCode
            ? response
            : await HandleDittoErrorResponseAsync(response, token);
    }

    private static void SetFilterForCount(List<KeyValuePair<string, string>> formData, string filter, string resourcesCondition)
    {
        formData.RemoveAll(x => x.Key == FilterParameter);

        if (string.IsNullOrEmpty(filter))
        {
            formData.Add(new KeyValuePair<string, string>(FilterParameter, resourcesCondition));

            return;
        }

        string? filters = null;
        if (filter.StartsWith(AndOperator, StringComparison.InvariantCultureIgnoreCase))
        {
            var filterWithoutEndParenteses = filter[..^1];
            filters = filterWithoutEndParenteses + "," + resourcesCondition + ")";
            formData.Add(new KeyValuePair<string, string>(FilterParameter, filters));
        }
        else
        {
            filters = AndOperator + "(" + filter + "," + resourcesCondition + ")";
        }

        formData.Add(new KeyValuePair<string, string>(FilterParameter, filters));
    }

    private async Task<IOperationResult<PermissionResult>> GetAllowedResourceIdsAsync(StringValues stringValues)
    {
        List<OperationDetail> matchedValues = ExtractMatchedValues(stringValues);
        var tenant = GetCurrentTenant();
        List<string> scope =
        [
            DeviceResourceTypeKey + DotKey + ReadKey
        ];

        int matchedValuesCount = matchedValues.Count;
        OperationDetail? highestPriorityOperation = matchedValuesCount == 0
            || matchedValues
                .DistinctBy(x => new { x.KeyReference, x.OperationType })
                .Count() != matchedValuesCount
            ? null
            : matchedValues
                .OrderByDescending(op => DittoReferences.PriorityReferences[op.KeyReference])
                .ThenByDescending(op => op.OperationType == SearchOperationPredicate.Equal ? 1 : 0)
                .FirstOrDefault();

        return await RetrieveAllowedResourcesIdsAsync(tenant, scope, highestPriorityOperation);
    }

    private async Task<IOperationResult<PermissionResult>> RetrieveAllowedResourcesIdsAsync
    (
        Tenant tenant,
        List<string> scope,
        OperationDetail? topPriorityOperation
    )
        => topPriorityOperation?.KeyReference switch
        {
            DittoReferences.THING_ID => await CheckUserPermissionsByThingIdAsync(tenant, scope, topPriorityOperation),
            DittoReferences.RESOURCE_ID => await CheckUserByResourceIdPermissionsAsync(scope, topPriorityOperation),
            DittoReferences.PARENT_ID => await CheckUserPermissionsByParentIdAsync(tenant, scope, topPriorityOperation),
            DittoReferences.NODE => await CheckUserPermissionsByNodeAsync(tenant, scope, topPriorityOperation),
            DittoReferences.GROUP => await CheckUserPermissionsByGroupAsync(tenant, scope, topPriorityOperation),
            _ => await CheckUserPermissionsByBranchAsync(tenant, scope),
        };

    #region Check Permissions
    //Evaluate by {tenantId}#devices.read
    private async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByBranchAsync(Tenant tenant, List<string> scope)
        => await CheckUserPermissionsByBranchAsync(tenant.Id.ToString(), scope, DeviceKey);

    //Evaluate by group/{assetGroupAlias}/{tenantAlias}#devices.read
    private Task<IOperationResult<PermissionResult>> CheckUserPermissionsByGroupAsync(Tenant tenant, List<string> scope, OperationDetail topPriorityOperation)
        => CheckUserPermissionsByUriAsync(GroupKey + SlashKey + topPriorityOperation.Value + SlashKey + tenant.Alias, scope);

    //Evaluate by parentId/{parentId}/{tenantAlias}#devices.read
    private async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByParentIdAsync(Tenant tenant, List<string> scope, OperationDetail topPriorityOperation)
        => await CheckUserPermissionsByUriAsync(ParentIdKey + SlashKey + topPriorityOperation.Value + SlashKey + tenant.Alias, scope);

    //Evaluate by node/{nodeId}/{tenantAlias}#devices.read
    private async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByNodeAsync(Tenant tenant, List<string> scope, OperationDetail topPriorityOperation)
        => await CheckUserPermissionsByUriAsync(NodeKey + SlashKey + topPriorityOperation.Value + SlashKey + tenant.Alias, scope);

    //Evaluate by {resourseId}#devices.read
    private async Task<IOperationResult<PermissionResult>> CheckUserByResourceIdPermissionsAsync(List<string> scope, OperationDetail topPriorityOperation)
        => await GetUserPermissionsByResourceIdAsync(new PermissionRequest(topPriorityOperation.Value + HashtagKey + string.Join(",", scope), IdKey));

    //Evaluate by {tenantAlias}/{thingId}#devices.read
    private async Task<IOperationResult<PermissionResult>> CheckUserPermissionsByThingIdAsync(Tenant tenant, List<string> scope, OperationDetail topPriorityOperation)
        => await CheckUserPermissionsByUriAsync(tenant.Alias + SlashKey + topPriorityOperation.Value, scope);
    #endregion

    #region Extract Predicates
    private static List<OperationDetail> ExtractMatchedValues(StringValues stringValues)
    {
        var matchedValues = new List<OperationDetail>();

        foreach (var value in stringValues)
        {
            if (value == null) continue;

            foreach (var predicate in PredicatesRegex)
            {
                var match = predicate.Value.Match(value);
                if (match.Success)
                {
                    string key = match.Groups[1].Value;

                    if (!DittoReferences.PriorityReferences.ContainsKey(key)) continue;

                    var operationType = predicate.Key == SearchOperationPredicate.Equal.ToDescription()
                        ? SearchOperationPredicate.Equal
                        : SearchOperationPredicate.In;

                    if (operationType == SearchOperationPredicate.Equal)
                    {
                        matchedValues.Add(new OperationDetail(operationType, key, match.Groups[2].Value));
                    }
                    else
                    {
                        var values = new List<string> { match.Groups[3].Value };
                        var rest = match.Groups[4].Value;

                        if (!string.IsNullOrEmpty(rest))
                        {
                            foreach (Match m in ValueRegexExtractor().Matches(rest))
                            {
                                values.Add(m.Groups[1].Value);
                            }
                        }

                        foreach (var val in values)
                        {
                            matchedValues.Add(new OperationDetail(operationType, key, val));
                        }
                    }
                }
            }
        }

        return matchedValues;
    }
    #endregion
}
