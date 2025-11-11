using AggregateTaskGenerator.Configs;
using AggregateTaskGenerator.Generators;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxDBEntity.Service;
using DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Params;
using DAE.IoT.InfluxDB.Client.Entities.InfluxTaskEntity.Service;
using Microsoft.Extensions.Logging;

namespace AggregateTaskGenerator;

public class App
{
    private readonly IInfluxTaskService _influxTaskService;
    private readonly ILogger<App> _logger;
    private readonly InfluxSettings _influxSettings;
    private const string _location = $"{nameof(App)}.{nameof(Run)}";
    private const string outputDir = "./Flux";

    public App(IInfluxTaskService influxTaskService, ILogger<App> logger, InfluxSettings influxSettings)
    {
        _influxTaskService = influxTaskService;
        _logger = logger;
        _influxSettings = influxSettings;
    }

    public async Task Run()
    {
        _logger.LogInformation($"Generating .flux files from level {_influxSettings.FromLevel} to {_influxSettings.ToLevel}.");

        TaskGenerator.GenerateTasks(_influxSettings.FromLevel, _influxSettings.ToLevel, _influxSettings.TaskTimeOffsetInSeconds, _influxSettings.Bucket, outputDir);

        _logger.LogInformation($"Flux files generated.");

        if (_influxSettings.SendTasksToInflux)
        {
            var getOrgIdResult = await _influxTaskService.GetOrgIDAsync(_influxSettings.Org);

            if (getOrgIdResult.HasErrors)
            {
                _logger.LogError($"{_location}: Failed to get Org ID: {string.Join("\n", getOrgIdResult.Errors.Select(x => x.PublicDescription))}");

                throw new Exception("Failed to get InfluxDB Org ID.");
            }

            foreach (var level in Enumerable.Range(_influxSettings.FromLevel, _influxSettings.ToLevel - _influxSettings.FromLevel + 1))
            {
                _logger.LogInformation($"Publishing task for level {level}.");

                var fileName = Path.Combine("./Flux", $"Aggregated-Level-{level}.flux");
                var fluxCode = File.ReadAllText(fileName);
                var taskName = Path.GetFileNameWithoutExtension(fileName);

                var publishTaskParams = new PublishTaskParams
                {
                    OrgID = getOrgIdResult.Result!,
                    Name = taskName,
                    Flux = fluxCode,
                    Status = "active"
                };

                var opResult = await _influxTaskService.PublishTaskAsync(publishTaskParams);

                if (opResult.HasErrors)
                {
                    _logger.LogError($"{_location}: Failed to create Influx tasks: {string.Join("\n", opResult.Errors.Select(x => x.PublicDescription))}");

                    throw new Exception("Failed to create Influx tasks.");
                }

                _logger.LogInformation($"Level {level} task published.");
            }
        }
    }
}