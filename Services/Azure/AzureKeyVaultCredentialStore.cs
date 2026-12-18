using System.Text;
using Azure;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using GithubConnection.Services.GitHub;

namespace GithubConnection.Services.Azure;

public static class AzureKeyVaultCredentialStore
{
    public static async Task<GitHubAppCredentials> LoadGitHubAppCredentialsAsync(
        CancellationToken cancellationToken = default)
    {
        var vaultUri = AzureKeyVaultSettings.ResolveVaultUri();
        Console.WriteLine($"Loading GitHub App credentials from Key Vault: {vaultUri}");

        var client = new SecretClient(vaultUri, new DefaultAzureCredential());

        var appId = await GetRequiredSecretAsync(client, AzureKeyVaultSettings.AppIdSecretName, cancellationToken);
        var clientId = await GetRequiredSecretAsync(client, AzureKeyVaultSettings.ClientIdSecretName, cancellationToken);
        var pemRaw = await GetRequiredSecretAsync(client, AzureKeyVaultSettings.PrivateKeyPemSecretName, cancellationToken);
        var pem = NormalizePem(pemRaw);

        return new GitHubAppCredentials
        {
            AppId = appId,
            ClientId = clientId,
            PrivateKeyPem = pem
        };
    }

    private static async Task<string> GetRequiredSecretAsync(
        SecretClient client,
        string secretName,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await client.GetSecretAsync(secretName, cancellationToken: cancellationToken);
            var value = response.Value.Value?.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Key Vault secret '{secretName}' is empty.");

            return value;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            throw new InvalidOperationException(
                $"Key Vault secret '{secretName}' was not found. Create it in the vault and try again.",
                ex);
        }
    }

    /// <summary>
    /// Accepts raw PEM, PEM with escaped newlines, or base64-encoded PEM.
    /// </summary>
    private static string NormalizePem(string value)
    {
        var text = value.Trim().Replace("\\n", "\n", StringComparison.Ordinal);

        if (text.Contains("BEGIN", StringComparison.Ordinal))
            return text;

        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(text)).Trim();
            if (decoded.Contains("BEGIN", StringComparison.Ordinal))
                return decoded.Replace("\\n", "\n", StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            // Not base64 — fall through with a clearer error.
        }

        throw new InvalidOperationException(
            $"Secret '{AzureKeyVaultSettings.PrivateKeyPemSecretName}' must contain a PEM private key " +
            "(-----BEGIN ... PRIVATE KEY-----) or a base64-encoded PEM.");
    }
}
