using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;

namespace GithubConnection.Services.GitHub;

public sealed class GitHubRepoService(IGitHubApi api)
{
    public Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync() =>
        api.ListRepositoriesAsync();

    public Task<IReadOnlyList<GitHubBranch>> ListBranchesAsync(GitHubRepository repository) =>
        api.ListBranchesAsync(repository);
}
