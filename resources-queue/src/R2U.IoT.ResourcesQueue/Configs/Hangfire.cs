using Hangfire;
using Hangfire.PostgreSql;
using R2U.IoT.ResourcesQueue.Jobs;
using R2U.IoT.ResourcesQueue.Jobs.ProcessInconsistentItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessQueueItemsJob;
using R2U.IoT.ResourcesQueue.Jobs.ProcessUnresponsiveItemsJob;
using GlobalConfiguration = Hangfire.GlobalConfiguration;

namespace R2U.IoT.ResourcesQueue.Configs;

public static class HangfireConfigurations
{
    public static void UseRecurrentJobs(this WebApplication app, IConfiguration configuration)
    {
        var client = app.Services.GetRequiredService<IRecurringJobManager>();

        client.UseRecurrentJob<ProcessQueueItemsJobConfiguration, ProcessQueueItemsJob>(configuration);
        client.UseRecurrentJob<ProcessInconsistentItemsJobConfig, ProcessInconsistentItemsJob>(configuration);
        client.UseRecurrentJob<ProcessUnresponsiveItemsJobConfig, ProcessUnresponsiveItemsJob>(configuration);
    }

    public static IServiceCollection AddHangfire(this IServiceCollection services, IConfiguration configuration)
    {
        GlobalConfiguration.Configuration
            .UseSerilogLogProvider()
            .UseDashboardMetrics();

        var hangfireConfig = configuration.GetSection(HangfireConfiguration.SectionName)
                .Get<HangfireConfiguration>()
                ?? throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(HangfireConfiguration.SectionName));

        services.AddHangfire((provider, config) =>
        {
            var connectionString = configuration.GetConnectionString(
                nameof(ConnectionStrings.EFConnection))
                ?? throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(nameof(ConnectionStrings.EFConnection)));

            config.UsePostgreSqlStorage(options =>
            {
                options.UseNpgsqlConnection(connectionString);
            });

            config.UseFilter(new AutomaticRetryAttribute
            {
                Attempts = hangfireConfig.MaxRetryCount,
                LogEvents = true,
                DelaysInSeconds = hangfireConfig.DelaysInSeconds,
                OnAttemptsExceeded = hangfireConfig.OnAttemptsExceeded == "Fail" ? AttemptsExceededAction.Fail : AttemptsExceededAction.Delete
            });
        });

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = hangfireConfig.WorkerCount;
            options.SchedulePollingInterval = TimeSpan.FromSeconds(15);
        });

        return services;
    }

    private static void UseRecurrentJob<TSection, TJob>(this IRecurringJobManager client, IConfiguration configuration) where TSection : JobConfiguration where TJob : IPeriodicJob
    {
        var JobConfig = configuration
            .GetSection(JobsConfiguration.SectionName)
            .GetSection(typeof(TSection).Name)
            .Get<TSection>();

        if (JobConfig is not null && JobConfig.Enabled)
        {
            client.AddOrUpdate<TJob>(
                JobConfig!.Name,
                job => job.ProcessAsync(),
                JobConfig!.Schedule,
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Utc,
                    QueueName = "default"
                });
        }
        else
        {
            client.RemoveIfExists(JobConfig!.Name);
        }
    }

    public static void AddHangfireDashboard(this WebApplication app)
    {
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = [],
            IgnoreAntiforgeryToken = true
        });
    }
}