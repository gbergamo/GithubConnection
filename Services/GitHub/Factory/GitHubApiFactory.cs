using GithubConnection.Services.Azure;
using GithubConnection.Services.GitHub.Interfaces;
using GithubConnection.Services.GitHub.Providers;

namespace GithubConnection.Services.GitHub.Factory;

public static class GitHubApiFactory
{
    public static async Task<IGitHubApi> CreateAsync(CancellationToken cancellationToken = default)
    {
        var credentials = await AzureKeyVaultCredentialStore.LoadGitHubAppCredentialsAsync(cancellationToken);
        return new GitHubAppApi(credentials.GetJwtIssuer(), credentials.PrivateKeyPem);
    }
}
