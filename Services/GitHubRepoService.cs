using Octokit;

namespace GithubConnection.Services;

public sealed class GitHubRepoService(GitHubClient client)
{
    public async Task<IReadOnlyList<Repository>> ListRepositoriesAsync()
    {
        var request = new RepositoryRequest
        {
            Sort = RepositorySort.Updated,
            Direction = SortDirection.Descending
        };

        var repos = await client.Repository.GetAllForCurrent(request);
        return repos
            .OrderByDescending(r => r.UpdatedAt)
            .ToList();
    }
}
