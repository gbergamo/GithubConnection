using GithubConnection.Services.GitHub.Interfaces;
using GithubConnection.Services.GitHub.Providers;

namespace GithubConnection.Services.GitHub.Factory;

public static class GitHubApiFactory
{
    public static IGitHubApi Create() =>
        new GitHubAppApi(
            GitHubAuth.GetJwtIssuer(),
            GitHubAuth.LoadPrivateKeyPem());
}
