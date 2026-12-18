namespace GithubConnection.Services.GitHub;

public sealed class GitHubAppCredentials
{
    public required string AppId { get; init; }
    public required string ClientId { get; init; }
    public required string PrivateKeyPem { get; init; }

    /// <summary>
    /// Issuer for the app JWT. Prefer Client ID when configured; otherwise App ID.
    /// </summary>
    public string GetJwtIssuer()
    {
        if (!string.IsNullOrWhiteSpace(ClientId))
            return ClientId.Trim();

        if (!string.IsNullOrWhiteSpace(AppId))
            return AppId.Trim();

        throw new InvalidOperationException("App ID or Client ID is required for GitHub App JWT.");
    }
}
