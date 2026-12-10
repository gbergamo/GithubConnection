using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;

namespace GithubConnection.Services.GitHub.Factory;

public static class GitHubApiFactory
{
    public static IGitHubApi Create(GitHubClientKind kind, string token) => kind switch
    {
        GitHubClientKind.Octokit => new OctokitGitHubApi(token),
        GitHubClientKind.Http => new HttpGitHubApi(token),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown GitHub client kind.")
    };
}
