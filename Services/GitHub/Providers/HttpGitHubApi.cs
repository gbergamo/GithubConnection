using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;
using System.Net.Http.Headers;

namespace GithubConnection.Services.GitHub;

public sealed partial class HttpGitHubApi : IGitHubApi, IDisposable
{
    private const int BATCH_SIZE = 100;
    private readonly HttpClient _http;

    public HttpGitHubApi(string token)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.github.com/")
        };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("GithubConnection");
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<string> GetCurrentUserLoginAsync()
    {
        var user = await _http.GetFromJsonAsync<GitHubUserDto>("user")
            ?? throw new InvalidOperationException("Failed to read the authenticated user.");

        return user.Login;
    }

    public async Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync()
    {
        var repos = new List<GitHubRepository>();
        var page = 1;

        while (true)
        {
            var batch = await _http.GetFromJsonAsync<List<GitHubRepoDto>>(
                $"user/repos?sort=updated&direction=desc&per_page={BATCH_SIZE}&page={page}");

            if (batch is null || batch.Count == 0)
                break;

            repos.AddRange(batch.Select(r => new GitHubRepository
            {
                Name = r.Name,
                FullName = r.FullName,
                CloneUrl = r.CloneUrl,
                Private = r.Private,
                Language = r.Language,
                UpdatedAt = r.UpdatedAt
            }));

            if (batch.Count < BATCH_SIZE)
                break;

            page++;
        }

        return repos.OrderByDescending(r => r.UpdatedAt).ToList();
    }

    public void Dispose() => _http.Dispose();
}
