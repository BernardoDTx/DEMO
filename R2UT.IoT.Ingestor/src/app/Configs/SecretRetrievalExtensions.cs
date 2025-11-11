using Dae.Vault.Client.Configs;
using Dae.Vault.Client.Options;
using Microsoft.Extensions.Configuration;

namespace R2UT.IoT.Ingestor.Configs;

public static class SecretRetrievalExtensions
{
    public static async Task<T> GetSecretOrThrowAsync<T>(this IConfiguration configuration, VaultSecretReference vaultSecretReference, CancellationToken cancellationToken = default)
    {
        vaultSecretReference.ValidateVaultSecretReferece();

        var vaultOptions = configuration
            .GetSection(VaultServerOptions.SectionName)
            .Get<VaultServerOptions>(); ;

        ArgumentNullException.ThrowIfNull(vaultOptions, VaultServerOptions.SectionName);

        var secret = await vaultOptions.GetSecretAsync<T>
        (
            tokenConfiguration: configuration.GetTokenConfiguration(),
            vaultBaseUrl: configuration.GetBaseUrl(),
            key: vaultSecretReference.Key!,
            path: vaultSecretReference.Path!
        )
        .ConfigureAwait(false);

        if (secret == null)
            throw new InvalidOperationException($"Secret with key '{vaultSecretReference.Key}' and path '{vaultSecretReference.Path}' could not be retrieved from Vault.");

        return secret;
    }
}