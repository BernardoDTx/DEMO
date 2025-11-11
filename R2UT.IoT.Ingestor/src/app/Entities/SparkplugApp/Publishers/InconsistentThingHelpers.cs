using System.Collections.Concurrent;
using DTx.Base.Common.LoggingExtensions;
using Microsoft.Extensions.Logging;
using R2UT.IoT.Ingestor.Configs;

namespace R2UT.IoT.Ingestor.Entities.SparkplugApp.Publishers;

public static class InconsistentThingHelpers
{
    public static Task FireInconsistentThingEventAsync
    (
        this InconsistentThingEventHandler handler,
        string ThingId,
        string NodeId,
        string AssetGroup,
        string? DeviceIdentifier = null)
    {
        if (!RebirthStore.NeedsRebirth(ThingId))
        {
            LoggerProvider.GetLogger<RebirthStore>()
                 .LogInformation($"{nameof(InconsistentThingHelpers)}.{nameof(FireInconsistentThingEventAsync)}: Skipping rebirth for ThingId: {ThingId}.");

            return Task.CompletedTask;
        }

        var args = new InconsistentThingEventArgs
        {
            ThingId = ThingId,
            NodeId = NodeId,
            AssetGroup = AssetGroup,
            DeviceIdentifier = DeviceIdentifier
        };

        RebirthStore.AddKey(ThingId);

        return handler.Invoke(args);
    }
}

/// <summary>
/// Thread-safe singleton class for storing DateTime values associated with device identifiers.
/// </summary>
public class RebirthStore
{
    private static readonly object _lock = new object();
    private static RebirthStore? _instance;
    private readonly ConcurrentDictionary<string, DateTime> _store;
    private static int MaxSecondsBetweenRebirths;

    /// <summary>
    /// Gets the singleton instance of ThreadSafeStringStore.
    /// </summary>
    public static RebirthStore Instance
    {
        get
        {
            InitializeStore(new RebirthsConfiguration { MaxSecondsBetweenRebirths = 60 }); // Default value, can be overridden

            return _instance;
        }
    }

    // Private constructor to prevent direct instantiation
    private RebirthStore(int maxSecondsBetweenRebirths)
    {
        MaxSecondsBetweenRebirths = maxSecondsBetweenRebirths;
        _store = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Adds a new key-value pair or updates an existing key with a new value.
    /// </summary>
    /// <param name="key">The key to add or update.</param>
    /// <param name="value">The DateTime value to associate with the key.</param>
    /// <returns>True if the key-value pair was added; false if the key was updated.</returns>
    public static void AddKey(string key)
    {
        Instance._store.AddOrUpdate(key, DateTime.UtcNow, (existingKey, existingValue) => DateTime.UtcNow);
    }

    /// <summary>
    /// Removes a key and its associated value from the store.
    /// </summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>True if the key was found and removed; otherwise, false.</returns>
    public static void RemoveKey(string key)
    {
        Instance._store.TryRemove(key, out _);
    }

    /// <summary>
    /// Gets the DateTime value associated with the specified key.
    /// </summary>
    /// <param name="key">The key to get the value for.</param>
    /// <param name="defaultValue">The default DateTime value to return if the key does not exist.</param>
    /// <returns>The DateTime value associated with the key, or the default value if the key does not exist.</returns>
    public static bool NeedsRebirth(string key)
    {
        Instance._store.TryGetValue(key, out var value);

        if (value == default)
        {
            return true; // Key does not exist, needs rebirth
        }

        var timeSinceLastUpdate = DateTime.UtcNow - value;

        return timeSinceLastUpdate.TotalSeconds >= MaxSecondsBetweenRebirths;
    }

    public static void InitializeStore(RebirthsConfiguration rebirthsConfiguration)
    {
        MaxSecondsBetweenRebirths = rebirthsConfiguration.MaxSecondsBetweenRebirths;

        if (_instance == null)
        {
            lock (_lock)
            {
                _instance ??= new RebirthStore(rebirthsConfiguration.MaxSecondsBetweenRebirths);
            }
        }
    }
}

