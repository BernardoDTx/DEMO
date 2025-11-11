using System.Text.Json;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Errors;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DTx.Base.Common.Misc;
using FluentValidation;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Validators;

public class InfluxAggregatedParamsValidator : AbstractValidator<InfluxAggregatedParams>
{
    public InfluxAggregatedParamsValidator()
    {
        RuleFor(x => x.AssetGroup)
            .NotEmpty().WithError(InfluxDBParamsErrors.UndefinedAssetGroup());

        RuleFor(x => x.From)
            .Must(BeIso8601Date).When(x => !string.IsNullOrEmpty(x.From))
            .WithError(InfluxDBParamsErrors.InvalidDateFormat(QueryParamsConstants.from));

        RuleFor(x => x.To)
            .Must(BeIso8601Date).When(x => !string.IsNullOrEmpty(x.To))
            .WithError(InfluxDBParamsErrors.InvalidDateFormat(QueryParamsConstants.to));

        RuleFor(x => x)
            .Must(BeFromEarlierThanTo)
            .WithError(InfluxDBParamsErrors.FromMustBeEarlierThanTo());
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

    private static bool BeFromEarlierThanTo(InfluxAggregatedParams x)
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
}