using GithubConnection.Models;

namespace GithubConnection.Services.GitHub.Interfaces;

public interface IGitHubApi
{
    Task<string> GetCurrentUserLoginAsync();
    Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync();
    Task<IReadOnlyList<GitHubBranch>> ListBranchesAsync(GitHubRepository repository);
}
