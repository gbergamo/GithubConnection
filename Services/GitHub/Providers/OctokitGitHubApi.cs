using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;
using Octokit;

namespace GithubConnection.Services.GitHub.Providers;

public sealed class OctokitGitHubApi : IGitHubApi
{
    private readonly GitHubClient _client;

    public OctokitGitHubApi(string token)
    {
        _client = new GitHubClient(new ProductHeaderValue("GithubConnection"))
        {
            Credentials = new Credentials(token)
        };
    }

    public async Task<string> GetCurrentUserLoginAsync()
    {
        var user = await _client.User.Current();
        return user.Login;
    }

    public async Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync()
    {
        var request = new RepositoryRequest
        {
            Sort = RepositorySort.Updated,
            Direction = SortDirection.Descending
        };

        var repos = await _client.Repository.GetAllForCurrent(request);
        return repos
            .OrderByDescending(r => r.UpdatedAt)
            .Select(r => new GitHubRepository
            {
                Name = r.Name,
                FullName = r.FullName,
                CloneUrl = r.CloneUrl,
                Private = r.Private,
                Language = r.Language,
                UpdatedAt = r.UpdatedAt
            })
            .ToList();
    }

    public async Task<IReadOnlyList<GitHubBranch>> ListBranchesAsync(GitHubRepository repository)
    {
        var (owner, name) = SplitFullName(repository.FullName);
        var branches = await _client.Repository.Branch.GetAll(owner, name);

        return branches
            .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
            .Select(b => new GitHubBranch
            {
                Name = b.Name,
                IsProtected = b.Protected
            })
            .ToList();
    }

    private static (string Owner, string Name) SplitFullName(string fullName)
    {
        var parts = fullName.Split('/', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
            throw new InvalidOperationException($"Invalid repository full name '{fullName}'.");

        return (parts[0], parts[1]);
    }
}
