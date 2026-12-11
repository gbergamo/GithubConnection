using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using GithubConnection.Models;
using GithubConnection.Services.GitHub.Interfaces;

namespace GithubConnection.Services.GitHub.Providers;

/// <summary>
/// Authenticates as a GitHub App (JWT), lists installations, and aggregates
/// repositories from every installation via installation access tokens.
/// </summary>
public sealed class GitHubAppApi : IGitHubApi, IDisposable
{
    private readonly HttpClient _http;

    public GitHubAppApi(string issuer, string privateKeyPem)
    {
        var jwt = GitHubAppJwt.Create(issuer, privateKeyPem);

        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.github.com/")
        };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("GithubConnection");
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", jwt);
    }

    public async Task<string> GetCurrentUserLoginAsync()
    {
        var app = await _http.GetFromJsonAsync<GitHubAppDto>("app")
            ?? throw new InvalidOperationException("Failed to read GitHub App details. Check App ID / Client ID and private key.");

        return $"GitHub App '{app.Name}' (slug: {app.Slug})";
    }

    public async Task<IReadOnlyList<GitHubRepository>> ListRepositoriesAsync()
    {
        var installations = await ListInstallationsAsync();
        if (installations.Count == 0)
            return [];

        Console.WriteLine($"Found {installations.Count} installation(s).");

        var repos = new List<GitHubRepository>();
        foreach (var installation in installations)
        {
            var account = installation.Account?.Login ?? $"installation:{installation.Id}";
            Console.WriteLine($"  Installation {installation.Id} on {account}...");

            var token = await CreateInstallationTokenAsync(installation.Id);
            var installationRepos = await ListInstallationRepositoriesAsync(token);

            Console.WriteLine($"    {installationRepos.Count} repo(s)");
            repos.AddRange(installationRepos);
        }

        return repos
            .GroupBy(r => r.FullName, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderByDescending(r => r.UpdatedAt)
            .ToList();
    }

    public async Task<IReadOnlyList<GitHubBranch>> ListBranchesAsync(GitHubRepository repository)
    {
        if (string.IsNullOrWhiteSpace(repository.AccessToken))
            throw new InvalidOperationException(
                $"Repository '{repository.FullName}' has no installation access token for listing branches.");

        var (owner, name) = SplitFullName(repository.FullName);
        using var requestHttp = CreateInstallationClient(repository.AccessToken);

        var branches = new List<GitHubBranch>();
        var page = 1;

        while (true)
        {
            var batch = await requestHttp.GetFromJsonAsync<List<GitHubBranchDto>>(
                $"repos/{owner}/{name}/branches?per_page=100&page={page}");

            if (batch is null || batch.Count == 0)
                break;

            branches.AddRange(batch.Select(b => new GitHubBranch
            {
                Name = b.Name,
                IsProtected = b.Protected
            }));

            if (batch.Count < 100)
                break;

            page++;
        }

        return branches
            .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public void Dispose() => _http.Dispose();

    private static (string Owner, string Name) SplitFullName(string fullName)
    {
        var parts = fullName.Split('/', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
            throw new InvalidOperationException($"Invalid repository full name '{fullName}'.");

        return (parts[0], parts[1]);
    }

    private async Task<IReadOnlyList<InstallationDto>> ListInstallationsAsync()
    {
        var result = new List<InstallationDto>();
        var page = 1;

        while (true)
        {
            var batch = await _http.GetFromJsonAsync<List<InstallationDto>>(
                $"app/installations?per_page=100&page={page}");

            if (batch is null || batch.Count == 0)
                break;

            result.AddRange(batch);
            if (batch.Count < 100)
                break;

            page++;
        }

        return result;
    }

    private async Task<string> CreateInstallationTokenAsync(long installationId)
    {
        using var response = await _http.PostAsync(
            $"app/installations/{installationId}/access_tokens",
            content: null);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to create installation token for {installationId}: {(int)response.StatusCode} {body}");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<InstallationTokenDto>()
            ?? throw new InvalidOperationException("Installation token response was empty.");

        return tokenResponse.Token;
    }

    private async Task<IReadOnlyList<GitHubRepository>> ListInstallationRepositoriesAsync(string installationToken)
    {
        using var requestHttp = CreateInstallationClient(installationToken);
        var repos = new List<GitHubRepository>();
        var page = 1;

        while (true)
        {
            var payload = await requestHttp.GetFromJsonAsync<InstallationReposDto>(
                $"installation/repositories?per_page=100&page={page}");

            if (payload is null || payload.Repositories.Count == 0)
                break;

            repos.AddRange(payload.Repositories.Select(r => new GitHubRepository
            {
                Name = r.Name,
                FullName = r.FullName,
                CloneUrl = r.CloneUrl,
                Private = r.Private,
                Language = r.Language,
                UpdatedAt = r.UpdatedAt,
                AccessToken = installationToken
            }));

            if (payload.Repositories.Count < 100)
                break;

            page++;
        }

        return repos;
    }

    private static HttpClient CreateInstallationClient(string installationToken)
    {
        var http = new HttpClient
        {
            BaseAddress = new Uri("https://api.github.com/")
        };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("GithubConnection");
        http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", installationToken);
        return http;
    }

    private sealed class GitHubAppDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;
    }

    private sealed class InstallationDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("account")]
        public InstallationAccountDto? Account { get; set; }
    }

    private sealed class InstallationAccountDto
    {
        [JsonPropertyName("login")]
        public string Login { get; set; } = string.Empty;
    }

    private sealed class InstallationTokenDto
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;
    }

    private sealed class InstallationReposDto
    {
        [JsonPropertyName("repositories")]
        public List<InstallationRepoDto> Repositories { get; set; } = [];
    }

    private sealed class InstallationRepoDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("full_name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("clone_url")]
        public string CloneUrl { get; set; } = string.Empty;

        [JsonPropertyName("private")]
        public bool Private { get; set; }

        [JsonPropertyName("language")]
        public string? Language { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; }
    }

    private sealed class GitHubBranchDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("protected")]
        public bool Protected { get; set; }
    }
}
