namespace R2UT.IoT.Manager.Entities.Handlers.Common;

using System.Text.RegularExpressions;
using Microsoft.Extensions.Primitives;

public partial class FieldsValidator
{
    [GeneratedRegex(@"[^,()]+(?:\([^()]*\))?")]
    private static partial Regex FieldsPattern();

    [GeneratedRegex(@"^([^()]+)(?:\(([^)]+)\))?$")]
    private static partial Regex FieldExtensionPattern();

    public static string ValidateRequestFields(IQueryCollection query, bool isSuperAdminOrIoTManager)
    {
        var fieldsExpression = string.Empty;
        bool restrictFieldsEnabled = !query.TryGetValue(RestrictFieldsQueryParameter, out StringValues flagRestrictFields) 
            || bool.TrueString.Equals(flagRestrictFields.ToString(), StringComparison.InvariantCultureIgnoreCase); //defualt state

        var fieldsShouldBeRestricted = !isSuperAdminOrIoTManager || restrictFieldsEnabled;

        if (query.TryGetValue(FieldsParameter, out StringValues fields))
        {
            if (fieldsShouldBeRestricted)
            {
                fieldsExpression = GetAllowedFields(fields.ToString());
            }
            else
            {
                fieldsExpression = fields.ToString();
            }
        }
        else if (fieldsShouldBeRestricted)
        {
            fieldsExpression = ThingsAllowedFieldsExpression;
        }

        return fieldsExpression;
    }

    private static string GetAllowedFields(string fieldsExpression)
    {
        var parsedFields = ParseFields(fieldsExpression);
        var allowedFields = FilterNotAllowedFields(parsedFields);

        return string.Join(",", allowedFields);
    }

    private static List<string> ParseFields(string fieldsExpression)
    {
        var matches = FieldsPattern().Matches(fieldsExpression);

        var fieldsList = new List<string>();

        if (matches.Count == 0)
        {
            return fieldsList;
        }

        foreach (Match match in matches)
        {
            fieldsList.Add(match.Value);
        }

        return ExpandFields(fieldsList);
    }

    private static List<string> ExpandFields(List<string> entries)
    {
        var output = new List<string>();

        foreach (var entry in entries)
        {
            var match = FieldExtensionPattern().Match(entry);
            if (match.Success)
            {
                string basePath = match.Groups[1].Value;
                string innerFields = match.Groups[2].Value;

                if (string.IsNullOrEmpty(innerFields))
                {
                    output.Add(basePath);
                }
                else
                {
                    var fields = innerFields.Split(',');
                    foreach (var field in fields)
                    {
                        output.Add($"{basePath}/{field}");
                    }
                }
            }
        }

        return output;
    }

    private static List<string> FilterNotAllowedFields(List<string> userFields)
    {
        List<string> allowedPatterns = ThingsAllowedFieldsList;
        List<string> allowedFields = [];

        foreach (var item in userFields)
        {
            foreach (var allowedfield in allowedPatterns)
            {
                if (item.StartsWith(allowedfield, StringComparison.InvariantCultureIgnoreCase))
                {
                    allowedFields.Add(item);
                    break;
                }
            }
        }

        return allowedFields;
    }
}