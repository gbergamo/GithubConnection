namespace GithubConnection.Services.GitHub;

public static class GitHubAuth
{
    /// <summary>Personal access token used by Octokit / HttpClient modes.</summary>
    public const string Token = "*****";

    // --- GitHub App credentials (option 3) ---

    /// <summary>Numeric App ID from the GitHub App settings page.</summary>
    public const string AppId = "6171008";

    /// <summary>Client ID (Iv1....). Used as JWT iss claim when set.</summary>
    public const string ClientId = "Iv23liZnPaiTeiVCnnhN";

    /// <summary>
    /// Folder that contains the GitHub App private key (.pem).
    /// Any <c>*.pem</c> file in this folder is used (prefer <c>github-app.pem</c> when present).
    /// </summary>
    public const string CredentialsFolder = "Credentials";

    /// <summary>Optional explicit file name inside <see cref="CredentialsFolder"/>. Leave empty to auto-pick.</summary>
    public const string PrivateKeyFileName = "";

    public static string LoadPrivateKeyPem()
    {
        var path = ResolvePrivateKeyPath();
        return File.ReadAllText(path);
    }

    private static string ResolvePrivateKeyPath()
    {
        foreach (var folder in EnumerateCredentialsFolders())
        {
            if (!Directory.Exists(folder))
                continue;

            if (!string.IsNullOrWhiteSpace(PrivateKeyFileName))
            {
                var explicitPath = Path.Combine(folder, PrivateKeyFileName);
                if (File.Exists(explicitPath))
                    return explicitPath;
                continue;
            }

            var preferred = Path.Combine(folder, "github-app.pem");
            if (File.Exists(preferred))
                return preferred;

            var pem = Directory.EnumerateFiles(folder, "*.pem").OrderBy(f => f).FirstOrDefault();
            if (pem is not null)
                return pem;
        }

        var searched = string.Join(Environment.NewLine + "  - ", EnumerateCredentialsFolders());
        throw new FileNotFoundException(
            $"No GitHub App private key (.pem) found under '{CredentialsFolder}'. Searched:{Environment.NewLine}  - {searched}{Environment.NewLine}" +
            "Download the .pem from the App settings and put it in the Credentials folder, then run again.");
    }

    private static IEnumerable<string> EnumerateCredentialsFolders()
    {
        yield return Path.GetFullPath(CredentialsFolder);
        yield return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, CredentialsFolder));

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            yield return Path.Combine(dir.FullName, CredentialsFolder);
            dir = dir.Parent;
        }
    }

    /// <summary>
    /// Issuer for the app JWT. Prefer Client ID when configured; otherwise App ID.
    /// </summary>
    public static string GetJwtIssuer()
    {
        if (!string.IsNullOrWhiteSpace(ClientId) && !ClientId.StartsWith("YOUR_", StringComparison.Ordinal))
            return ClientId.Trim();

        if (!string.IsNullOrWhiteSpace(AppId) && !AppId.StartsWith("YOUR_", StringComparison.Ordinal))
            return AppId.Trim();

        throw new InvalidOperationException("Set GitHubAuth.AppId and/or GitHubAuth.ClientId for GitHub App mode.");
    }
}
