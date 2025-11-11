using System.Linq.Expressions;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using R2UT.IoT.Ingestor.Entities.Data;
using R2UT.SparkplugNet.Core.Data;
using R2UT.SparkplugNet.Core.Interfaces;

namespace R2UT.IoT.Ingestor.Entities.Repositories;

public class KnownDeviceMetricsDatabase(IDbContextFactory<IngestorDbContext> dbFactory, ILogger<KnownDeviceMetricsDatabase> logger) : IKnownDeviceMetricsDatabase
{
    private readonly IDbContextFactory<IngestorDbContext> _dbFactory = dbFactory;
    private readonly ILogger<KnownDeviceMetricsDatabase> _logger = logger;

    public async Task<IVoidOperationResult> AddDeviceMetricsAsync(List<DeviceMetricMap> reducedKnowDeviceMetrics)
    {
        VoidOperationResult result = new VoidOperationResult();
        await using var dbContext = await GetDbContextAsync();

        try
        {
            var thingIds = new HashSet<string>(reducedKnowDeviceMetrics.Select(x => x.ThingId));

            result.AddErrorsFrom(await RemoveDeviceMetricsAsync(x => thingIds.Contains(x.ThingId)));

            if (result.HasErrors)
                return result;

            ClearTracking(dbContext);

            dbContext.DeviceMetricMaps.AddRange(reducedKnowDeviceMetrics);

            await dbContext.SaveChangesAsync();
            ClearTracking(dbContext);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(AddDeviceMetricsAsync)}: Failed to add device metrics: {ex.Message}");

            return result.AddError(Error.Failure(
                $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(AddDeviceMetricsAsync)}: Failed to add device metrics.",
                ex.Message
            ));
        }
    }

    public async Task<IVoidOperationResult> ClearStorageAsync()
    {
        VoidOperationResult result = new VoidOperationResult();

        await using var dbContext = await GetDbContextAsync();

        try
        {
            await dbContext.DeviceMetricMaps.ExecuteDeleteAsync();

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(ClearStorageAsync)}: Failed to clear storage: {ex.Message}");

            return result.AddError(Error.Failure(
                $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(ClearStorageAsync)}: Failed to clear storage.",
                ex.Message
            ));
        }
    }

    public async Task<IOperationResult<List<DeviceMetricMap>>> GetDeviceMetricsAsync(Expression<Func<DeviceMetricMap, bool>> predicate)
    {
        var result = new OperationResult<List<DeviceMetricMap>>();
        await using var dbContext = await GetDbContextAsync();
        try
        {
            var deviceMetrics = await dbContext.DeviceMetricMaps
                .Where(predicate)
                .AsNoTracking()
                .ToListAsync();

            return result.SetValue(deviceMetrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(GetDeviceMetricsAsync)}: Failed to get device metrics: {ex.Message}");
            return result.AddError(Error.Failure(
                $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(GetDeviceMetricsAsync)}: Failed to get device metrics.",
                ex.Message
            ));
        }
    }

    public async Task<IOperationResult<List<DeviceMetricMap>>> GetDeviceMetricsAsync(string thingId)
    {
        var result = new OperationResult<List<DeviceMetricMap>>();
        await using var dbContext = await GetDbContextAsync();

        try
        {
            var deviceMetrics = await dbContext.DeviceMetricMaps
                .FromSqlInterpolated($"SELECT d.\"ThingId\", d.\"Alias\", d.\"Name\", d.\"PhysicalDeviceName\" FROM \"DeviceMetricMap\" AS d WHERE d.\"ThingId\" = {thingId}")
                .AsNoTracking()
                .ToListAsync();

            return result.SetValue(deviceMetrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(GetDeviceMetricsAsync)}: Failed to get device metrics: {ex.Message}");
            return result.AddError(Error.Failure(
                $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(GetDeviceMetricsAsync)}: Failed to get device metrics.",
                ex.Message
            ));
        }
    }

    public async Task<IVoidOperationResult> RemoveDeviceMetricsAsync(Expression<Func<DeviceMetricMap, bool>> predicate)
    {
        VoidOperationResult result = new VoidOperationResult();
        await using var dbContext = await GetDbContextAsync();

        try
        {
            var deviceMetrics = await dbContext.DeviceMetricMaps
                .Where(predicate)
                .ExecuteDeleteAsync();

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(RemoveDeviceMetricsAsync)}: Failed to remove device metrics: {ex.Message}");
            return result.AddError(Error.Failure(
                $"{nameof(KnownDeviceMetricsDatabase)}.{nameof(RemoveDeviceMetricsAsync)}: Failed to remove device metrics.",
                ex.Message
            ));
        }
    }

    private static void ClearTracking(IngestorDbContext dbContext)
    {
        dbContext.ChangeTracker.Clear();
    }

    private async Task<IngestorDbContext> GetDbContextAsync()
        => await _dbFactory.CreateDbContextAsync();
}