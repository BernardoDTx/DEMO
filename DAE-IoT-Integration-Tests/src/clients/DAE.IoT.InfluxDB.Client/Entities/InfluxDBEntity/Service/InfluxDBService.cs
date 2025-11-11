using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Queries;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Builders.Results;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Generators;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Results;
using DTx.Base.Common.Misc;
using DTx.Base.Common.OperationResultBase;
using FluentValidation;
using FluentValidation.Results;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Core.Flux.Domain;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Logging;
using DTxError = DTx.Base.Common.ErrorHandler.Error;

namespace DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;

public class InfluxDBService
(
    InfluxDBClient influxClient,
    InfluxDBSettings settings,
    IValidator<InfluxHistoryParams> historyParamsValidator,
    IValidator<InfluxAggregatedParams> aggregatedParamsValidator,
    IValidator<InfluxDataAggregationParams> dataAggregationParamsValidator,
    ILogger<InfluxDBService> logger
)
    : IInfluxDBService
{
    private const string Field = "Double";
    private readonly InfluxDBClient _influxClient = influxClient;
    private readonly InfluxDBSettings _settings = settings;
    private readonly IValidator<InfluxHistoryParams> _historyParamsValidator = historyParamsValidator;
    private readonly IValidator<InfluxAggregatedParams> _aggregatedParamsValidator = aggregatedParamsValidator;
    private readonly IValidator<InfluxDataAggregationParams> _dataAggregationParamsValidator = dataAggregationParamsValidator;
    private readonly ILogger<InfluxDBService> _logger = logger;
    private readonly string _bucket = settings.Bucket.IfIsNullOrEmptyThen("influxdb");
    private readonly string _measurement = "history";

    public async Task<IVoidOperationResult> InsertAnyPointAsync(List<(string key, string value)> insertParams)
    {
        var opResult = new VoidOperationResult();
        var writeApiAsync = _influxClient.GetWriteApiAsync();
        PointData metricPoint = PointData
            .Measurement(_measurement)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ns);

        foreach (var (key, value) in insertParams)
        {
            if (key == "Field")
            {
                var fieldValue = value;
                var valueValue = insertParams.FirstOrDefault(x => x.key == "Value").value;
                
                metricPoint = metricPoint.Field(fieldValue, valueValue);
            }
            else if (key == "Value")
            {
                continue;
            }
            else
            {
                metricPoint = metricPoint.Tag(key, value);
            }
        }

        try
        {
            await writeApiAsync.WritePointAsync(metricPoint, _settings.Bucket, _settings.Org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(InsertAnyPointAsync)}: Error trying to insert points to InfluxDB. {ex.Message}");

            opResult.AddError(DTxError.Failure($"{nameof(InsertAnyPointAsync)}", $"Error trying to insert points to InfluxDB.", ex.Message));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> InsertDeviceMetricAsync(InsertDeviceParams insertParams)
    {
        var opResult = new VoidOperationResult();
        var writeApiAsync = _influxClient.GetWriteApiAsync();
        var metricPoint = PointData.Measurement(insertParams.Measurement)
            .Tag("thing", insertParams.Thing)
            .Tag("name", insertParams.Name)
            .Tag("group", insertParams.AssetGroup)
            .Tag("nodeId", insertParams.NodeId)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ns)
            .Tag("alias", insertParams.Alias)
            .Tag("type", insertParams.Type)
            .Field(insertParams.Field, insertParams.Value)
            .Tag("messageType", insertParams.MessageType);

        try
        {
            await writeApiAsync.WritePointAsync(metricPoint, _settings.Bucket, _settings.Org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(InsertDeviceMetricAsync)}: Error trying to insert points to InfluxDB. {ex.Message}");

            opResult.AddError(DTxError.Failure($"{nameof(InsertDeviceMetricAsync)}", $"Error trying to insert points to InfluxDB.", ex.Message));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> WritePointsAsync(List<InsertDeviceParams> insertParams)
    {
        var opResult = new VoidOperationResult();
        var writeApiAsync = _influxClient.GetWriteApiAsync();
        var pointsList = new List<PointData>();

        foreach (var insertParam in insertParams)
        {
            var metricPoint = PointData.Measurement(insertParam.Measurement)
                .Tag("thing", insertParam.Thing)
                .Tag("name", insertParam.Name)
                .Tag("group", insertParam.AssetGroup)
                .Tag("nodeId", insertParam.NodeId)
                .Timestamp(DateTime.UtcNow, WritePrecision.Ns)
                .Tag("alias", insertParam.Alias)
                .Tag("type", insertParam.Type)
                .Field(insertParam.Field, insertParam.Value)
                .Tag("messageType", insertParam.MessageType);

            pointsList.Add(metricPoint);
        }

        try
        {
            await writeApiAsync.WritePointsAsync(pointsList, _settings.Bucket, _settings.Org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(WritePointsAsync)}: Error trying to insert points to InfluxDB. {ex.Message}");

            opResult.AddError(DTxError.Failure($"{nameof(WritePointsAsync)}", $"Error trying to insert points to InfluxDB.", ex.Message));
        }

        return opResult;
    }

    public async Task<IOperationResult<InfluxHistoryResult>> QueryHistoryDataAsync(InfluxHistoryParams histParams)
    {
        var validationResult = _historyParamsValidator.Validate(histParams);

        if (!validationResult.IsValid)
        {
            return AddErrorsToOperationResult<InfluxHistoryResult>(validationResult, nameof(QueryHistoryDataAsync));
        }

        var buildParamsWithDefaults = InfluxParamsBuilder.BuildInfluxHistoryParamsWithDefaults(histParams);

        string fluxQuery = InfluxuQueryBuilder.BuildHistoryDataQuery(_bucket, buildParamsWithDefaults);

        return await PerformQueryHistoryDataAsync(fluxQuery);
    }

    public async Task<IOperationResult<List<AggregatedMetricResult>>> QueryHistoryDataWithAggregationOperationsAsync(InfluxDataAggregationParams parameters)
    {
        var validationResult = _dataAggregationParamsValidator.Validate(parameters);

        if (!validationResult.IsValid)
        {
            return AddErrorsToOperationResult<List<AggregatedMetricResult>>(validationResult, nameof(QueryHistoryDataWithAggregationOperationsAsync));
        }
        
        var opResult = new OperationResult<List<AggregatedMetricResult>>();
        var queryApi = _influxClient.GetQueryApi();

        try
        {
            var aggregatedMetricResultList = await GetAggregatedDataAsync(queryApi, parameters);

            return opResult.SetValue(aggregatedMetricResultList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(QueryHistoryDataWithAggregationOperationsAsync)}: Error trying to retrieve data from InfluxDB. {ex.Message}");

            return opResult.AddError(DTxError.Failure($"{nameof(QueryHistoryDataWithAggregationOperationsAsync)}", $"Error trying to retrieve data from InfluxDB.", ex.Message));
        }
    }

    private async Task<List<AggregatedMetricResult>> GetAggregatedDataAsync(QueryApi queryApi, InfluxDataAggregationParams parameters)
    {
        var buildParamsWithDefaults = InfluxParamsBuilder.BuildInfluxDataAggregationParamsWithDefaults(parameters);

        string getAggregatedDataQuery = InfluxuQueryBuilder.GetAggregatedDataQuery(_bucket, buildParamsWithDefaults);

        List<FluxTable> tables = await queryApi.QueryAsync(getAggregatedDataQuery, _settings.Org);

        List<AggregatedMetricResult> records = [];

        foreach (var table in tables)
        {
            foreach (var record in table.Records)
            {
                var aggregatedMetricResult = InfluxResultBuilder.BuildAggregatedMetric(record);

                records.Add(aggregatedMetricResult);
            }
        }

        return records;
    }

    public async Task<IOperationResult<InfluxAggregatedResult>> QueryAggregatedDataAsync(InfluxAggregatedParams aggParams)
    {
        var validationResult = _aggregatedParamsValidator.Validate(aggParams);

        if (!validationResult.IsValid)
        {
            return AddErrorsToOperationResult<InfluxAggregatedResult>(validationResult, nameof(QueryAggregatedDataAsync));
        }

        var (fluxNumMetricsQuery, fluxSumMetricsQuery) = InfluxuQueryBuilder.BuildAggregatedDataQuery(_bucket, aggParams);

        return await PerformQueryAggregatedDataAsync(fluxNumMetricsQuery, fluxSumMetricsQuery, aggParams);
    }

    public async Task<IVoidOperationResult> PerformTasksForNLevelsAsync(int levels, string outputDir)
    {
        IVoidOperationResult opResult = new VoidOperationResult();

        try
        {
            TaskGenerator.GenerateTasks(levels, outputDir);

            foreach (var file in Directory.GetFiles(outputDir, "*.flux"))
            {
                string fluxQuery = System.IO.File.ReadAllText(file);
                opResult = await PerformQueryAsync(fluxQuery);

                if (!opResult.IsSuccess)
                {
                    _logger.LogError($"{nameof(InfluxDBService)}.{nameof(PerformTasksForNLevelsAsync)}: Error executing task for file {file}.");

                    return opResult.AddError(DTxError.Failure($"{nameof(PerformTasksForNLevelsAsync)}", $"Error executing task for file {file}."));
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(PerformTasksForNLevelsAsync)}: An error occurred while executing tasks. {ex.Message}");

            return opResult.AddError(DTxError.Failure($"{nameof(PerformTasksForNLevelsAsync)}", $"An error occurred while executing tasks.", ex.Message));
        }

        return opResult;
    }

    public async Task<IVoidOperationResult> DeletePointsAsync(DeletePointsParams deleteParams)
    {
        var opResult = new VoidOperationResult();
        var deleteApi = _influxClient.GetDeleteApi();
        try
        {
            await deleteApi.Delete(
                deleteParams.StartTime,
                deleteParams.StopTime,
                deleteParams.Predicate,
                _settings.Bucket,
                _settings.Org
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(DeletePointsAsync)}: Error trying to delete InfluxDB points. {ex.Message}");

            return opResult.AddError(DTxError.Failure($"{nameof(DeletePointsAsync)}", $"Error trying to delete InfluxDB points.", ex.Message));
        }

        return opResult;
    }

    private async Task<IOperationResult<InfluxHistoryResult>> PerformQueryHistoryDataAsync(string fluxQuery)
    {
        var opResult = new OperationResult<InfluxHistoryResult>();
        var queryApi = _influxClient.GetQueryApi();

        try
        {
            int i = 0;
            List<Metric> records = [];
            InfluxHistoryResult influxRecord = null;
            List<FluxTable> tables = await queryApi.QueryAsync(fluxQuery, _settings.Org);

            foreach (var table in tables)
            {
                foreach (var record in table.Records)
                {
                    if (i == 0)
                    {
                        influxRecord = InfluxResultBuilder.BuildInfluxHistoryResult(record);
                        i++;
                    }

                    records.Add(InfluxResultBuilder.BuildMetric(record));
                }
            }

            if (influxRecord == null)
            {
                _logger.LogWarning($"{nameof(InfluxDBService)}.{nameof(PerformQueryHistoryDataAsync)}: No records found for the query.");

                return opResult.AddError(DTxError.Failure($"{nameof(PerformQueryHistoryDataAsync)}", "No records found for the query."));
            }

            influxRecord.Metrics.AddRange(records);

            return opResult.SetValue(influxRecord);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(PerformQueryHistoryDataAsync)}: Error trying to retrieve data from InfluxDB. {ex.Message}");

            return opResult.AddError(DTxError.Failure($"{nameof(PerformQueryHistoryDataAsync)}", $"Error trying to retrieve data from InfluxDB.", ex.Message));
        }
    }
    private async Task<IVoidOperationResult> PerformQueryAsync(string fluxQuery)
    {
        var opResult = new VoidOperationResult();
        var queryApi = _influxClient.GetQueryApi();

        try
        {
            await queryApi.QueryAsync(fluxQuery, _settings.Org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(PerformQueryAsync)}: Error trying to execute query. {ex.Message}");

            opResult.AddError(DTxError.Failure($"{nameof(PerformQueryHistoryDataAsync)}", $"Error trying to execute query.", ex.Message));
        }

        return opResult;
    }

    private async Task<IOperationResult<InfluxAggregatedResult>> PerformQueryAggregatedDataAsync(string fluxNumMetricsQuery, string fluxSumMetricsQuery, InfluxAggregatedParams aggParams)
    {
        var opResult = new OperationResult<InfluxAggregatedResult>();
        var queryApi = _influxClient.GetQueryApi();

        try
        {
            var fluxNumMetricsTask = queryApi.QueryAsync(fluxNumMetricsQuery, _settings.Org);
            var fluxSumMetricsTask = queryApi.QueryAsync(fluxSumMetricsQuery, _settings.Org);

            await Task.WhenAll(fluxNumMetricsTask, fluxSumMetricsTask);

            var fluxSumMetrics = fluxSumMetricsTask.Result;
            var fluxNumMetrics = fluxNumMetricsTask.Result;

            var numMetrics = fluxNumMetrics
                .SelectMany(table => table.Records)
                .ToList();

            var sumMetrics = fluxSumMetrics
                .SelectMany(table => table.Records)
                .ToList();

            DateTime? start = aggParams.From.IsNullOrEmpty() ? null : DateTime.Parse(aggParams.From);
            DateTime? stop = aggParams.To.IsNullOrEmpty() ? null : DateTime.Parse(aggParams.To);
            string assetGroup = aggParams.AssetGroup;
            string measurement = aggParams.TimeseriesNamespace;
            InfluxAggregatedResult influxAggregatedResult = null;
            int i = 0;

            List<InfluxMetricNumAndSum> influxMetricMeanAndSums = [];

            foreach (var numMetric in numMetrics)
            {
                string? name = numMetric.GetValueByKey("name")?.ToString();
                var sumMetric = sumMetrics.FirstOrDefault(record => record.GetValueByKey("name")?.ToString() == name);

                if (i == 0)
                {
                    influxAggregatedResult = InfluxResultBuilder.BuildInfluxAggregatedResult(start, stop, assetGroup, measurement, numMetric, Field);
                    i++;
                }

                influxMetricMeanAndSums.Add(InfluxResultBuilder.BuildInfluxInfluxMetricMeanAndSums(name, sumMetric, numMetric));
            }

            if (influxAggregatedResult == null)
            {
                _logger.LogWarning($"{nameof(InfluxDBService)}.{nameof(PerformQueryAggregatedDataAsync)}: No records found for the query.");

                return opResult.AddError(DTxError.NotFound($"{nameof(PerformQueryAggregatedDataAsync)}", "No records found for the query."));
            }

            influxAggregatedResult.MetricNumAndSumList.AddRange(influxMetricMeanAndSums);

            return opResult.SetValue(influxAggregatedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(InfluxDBService)}.{nameof(PerformQueryAggregatedDataAsync)}: Error trying to retrieve data from InfluxDB. {ex.Message}");

            return opResult.AddError(DTxError.Failure($"{nameof(PerformQueryAggregatedDataAsync)}", $"Error trying to retrieve data from InfluxDB.", ex.Message));
        }
    }

    private OperationResult<T> AddErrorsToOperationResult<T>(ValidationResult validationResult, string methodName)
    {
        var opResult = new OperationResult<T>();

        foreach (var error in validationResult.Errors)
        {
            _logger.LogError(
                $"{nameof(InfluxDBService)}.{methodName}: Validation failed for parameters. {error.ErrorMessage}"
            );

            opResult.AddError(
                DTxError.Validation(error.ErrorCode, "A validation error has occurred.", error.ErrorMessage)
            );
        }

        return opResult;
    }
}