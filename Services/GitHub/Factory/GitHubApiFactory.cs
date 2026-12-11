using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;
using GithubConnection.Services.GitHub.Providers;

namespace GithubConnection.Services.GitHub.Factory;

public static class GitHubApiFactory
{
    public static IGitHubApi Create(GitHubClientKind kind) => kind switch
    {
        GitHubClientKind.Octokit => new OctokitGitHubApi(GitHubAuth.Token),
        GitHubClientKind.Http => new HttpGitHubApi(GitHubAuth.Token),
        GitHubClientKind.GitHubApp => new GitHubAppApi(
            GitHubAuth.GetJwtIssuer(),
            GitHubAuth.LoadPrivateKeyPem()),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown GitHub client kind.")
    };
}
