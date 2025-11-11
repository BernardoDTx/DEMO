using System.Text.RegularExpressions;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Constants;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Errors;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DTx.Base.Common.Misc;
using FluentValidation;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Validators;

public class InfluxDataAggregationParamsValidator : AbstractValidator<InfluxDataAggregationParams>
{   
    public InfluxDataAggregationParamsValidator()
    {
        RuleFor(x => x.ThingId)
            .NotEmpty().WithError(InfluxDBParamsErrors.UndefinedThingId());

        RuleFor(x => x.From)
            .Must(BeIso8601Date).When(x => !string.IsNullOrEmpty(x.From))
            .WithError(InfluxDBParamsErrors.InvalidDateFormat(QueryParamsConstants.from));

        RuleFor(x => x.To)
            .Must(BeIso8601Date).When(x => !string.IsNullOrEmpty(x.To))
            .WithError(InfluxDBParamsErrors.InvalidDateFormat(QueryParamsConstants.to));

        RuleFor(x => x)
            .Must(BeFromEarlierThanTo)
            .WithError(InfluxDBParamsErrors.FromMustBeEarlierThanTo());

        RuleFor(x => x.Limit)
            .Must(v => v <= InfluxParamsDefaults.MaxLimit && v > 0)
            .When(x => x.Limit.HasValue)
            .WithError(InfluxDBParamsErrors.InvalidLimit());

        RuleFor(x => x.Sort)
            .Must(v => ValidOptions.ValidSortOptions.Contains(v) || string.IsNullOrEmpty(v))
            .WithError(InfluxDBParamsErrors.InvalidOptions(QueryParamsConstants.sort, ValidOptions.ValidSortOptions));

        RuleFor(x => x.Aggregation)
            .Must(v => ValidOptions.ValidAggregationOptions.Contains(v))
            .WithError(InfluxDBParamsErrors.InvalidOptions(QueryParamsConstants.aggregation, ValidOptions.ValidAggregationOptions));

        RuleFor(x => x.Window)
            .Must(BeValidWindow)
            .WithError(InfluxDBParamsErrors.InvalidInfluxTime(QueryParamsConstants.window));

        RuleFor(x => x.Precision)
            .Must(v => BeValidWindow(v) || string.IsNullOrEmpty(v))
            .WithError(InfluxDBParamsErrors.InvalidInfluxTime(QueryParamsConstants.precision));
    }

    private static bool BeIso8601Date(string value)
    {
        return DateTime.TryParseExact(
            value,
            "yyyy-MM-ddTHH:mm:ss.fffZ",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal,
            out _
        );
    }

    private static bool BeFromEarlierThanTo(InfluxDataAggregationParams x)
    {
        if (!string.IsNullOrEmpty(x.From) && !string.IsNullOrEmpty(x.To))
        {
            if (DateTime.TryParse(x.From, out var fromDate) &&
                DateTime.TryParse(x.To, out var toDate))
            {
                return fromDate < toDate;
            }
        }
        return true;
    }

    private static bool BeValidWindow(string? window)
    {
        if (string.IsNullOrEmpty(window))
            return false;

        var regex = new Regex(@"^(\d+(ns|us|ms|s|m|h|d|w))+$", RegexOptions.IgnoreCase);
        return regex.IsMatch(window);
    }

}