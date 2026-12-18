namespace GithubConnection.Services.Azure;

/// <summary>
/// Azure Key Vault location and secret names for GitHub App credentials.
/// Override <see cref="VaultUri"/> with env var AZURE_KEY_VAULT_URI when needed.
/// </summary>
public static class AzureKeyVaultSettings
{
    /// <summary>Key Vault URI, e.g. https://my-vault.vault.azure.net/</summary>
    public const string VaultUri = "https://YOUR_VAULT_NAME.vault.azure.net/";

    public const string AppIdSecretName = "github-app-id";
    public const string ClientIdSecretName = "github-client-id";
    public const string PrivateKeyPemSecretName = "github-app-pem";

    public static Uri ResolveVaultUri()
    {
        var fromEnv = Environment.GetEnvironmentVariable("AZURE_KEY_VAULT_URI");
        var value = !string.IsNullOrWhiteSpace(fromEnv) ? fromEnv.Trim() : VaultUri.Trim();

        if (string.IsNullOrWhiteSpace(value)
            || value.Contains("YOUR_VAULT_NAME", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Set AzureKeyVaultSettings.VaultUri or environment variable AZURE_KEY_VAULT_URI " +
                "(example: https://my-vault.vault.azure.net/).");
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            throw new InvalidOperationException($"Invalid Key Vault URI: '{value}'.");

        return uri;
    }
}
