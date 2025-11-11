using Dae.Vault.Client.Configs;
using Dae.Vault.Client.Options;
using DTx.Base.ApplyMigrations;
using Microsoft.EntityFrameworkCore;
using R2U.IoT.ResourcesQueue.Constants;
using R2U.IoT.ResourcesQueue.Entities.Data;

namespace R2U.IoT.ResourcesQueue.Configs;

internal static class ConfigureDbContexts
{
    public static async Task<IServiceCollection> AddApplicationDbContextAsync(this IServiceCollection services, IConfiguration configuration, string[] args, CancellationToken cancellationToken = default)
    {
        DatabaseSettings databaseSettings = configuration
            .GetSection(DatabaseSettings.SectionName)
            .Get<DatabaseSettings>() ??
            throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(DatabaseSettings.SectionName));

        string connectionString = databaseSettings.UseEFConnection
            ? configuration.GetConnectionString(ConstantStrings.EFConnection) ??
                throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(ConstantStrings.EFConnection))
            : await configuration.GetSecretOrThrowAsync<string>(databaseSettings, cancellationToken).ConfigureAwait(false);

        services.AddDbContext<ResourcesQueueDbContext>(options =>
            options.UseNpgsql(connectionString),
            ServiceLifetime.Scoped,
            ServiceLifetime.Scoped);

        if (databaseSettings.UpdateDatabaseOnStartup)
        {
            (_, _) = await new ConnectionStringProvider(connectionString!)
                .ApplyDatabaseMigrationsAsync<ResourcesQueueDbContext>(args)
                .ConfigureAwait(false);
        }

        return services;
    }

    public static async Task<T> GetSecretOrThrowAsync<T>(this IConfiguration configuration, DatabaseSettings vaultSecretReference, CancellationToken cancellationToken = default)
    {
        vaultSecretReference.ValidateVaultSecretReferece();

        var vaultOptions = configuration
            .GetSection(VaultServerOptions.SectionName)
            .Get<VaultServerOptions>();

        if (vaultOptions == null)
            throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg(VaultServerOptions.SectionName));

        var secret = await vaultOptions.GetSecretAsync<T>(
                tokenConfiguration: configuration.GetClientCredentialsTokenConfiguration(),
                vaultBaseUrl: configuration.GetGlobalConfigurationBaseUrl(),
                key: vaultSecretReference.Key!,
                path: vaultSecretReference.Path!)
            .ConfigureAwait(false);

        if (secret == null)
            throw new InvalidOperationException($"Secret with key '{vaultSecretReference.Key}' and path '{vaultSecretReference.Path}' could not be retrieved from Vault.");

        return secret;
    }
}