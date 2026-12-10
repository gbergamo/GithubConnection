using GithubConnection.Models;
using GithubConnection.Services;
using GithubConnection.Services.GitHub;
using GithubConnection.Services.GitHub.Factory;
using GithubConnection.Services.Runners;

var clonesRoot = Path.Combine(Environment.CurrentDirectory, "clones");

Console.WriteLine("GithubConnection — clone & run a .NET repo from your account");
Console.WriteLine();

try
{
    var kind = PromptClientKind();
    var api = GitHubApiFactory.Create(kind, GitHubAuth.Token);

    Console.WriteLine($"Using {kind} client.");
    var login = await api.GetCurrentUserLoginAsync();
    Console.WriteLine($"Authenticated as {login}");

    var repoService = new GitHubRepoService(api);

    Console.WriteLine("Fetching repositories...");
    var repos = await repoService.ListRepositoriesAsync();

    if (repos.Count == 0)
    {
        Console.WriteLine("No repositories found for this account.");
        return;
    }

    Console.WriteLine($"Found {repos.Count} repositories.");
    Console.WriteLine();

    for (var i = 0; i < repos.Count; i++)
        Console.WriteLine($"  {i + 1}. {FormatRepo(repos[i])}");

    Console.WriteLine();
    var selected = repos[ReadChoice(repos.Count, "repository") - 1];
    Console.WriteLine($"Selected {selected.FullName}");

    var cloneService = new GitCloneService(GitHubAuth.Token);
    var localPath = await cloneService.CloneAsync(selected, clonesRoot);

    await DotNetRunner.RunAsync(localPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

static GitHubClientKind PromptClientKind()
{
    Console.WriteLine("Choose GitHub client:");
    Console.WriteLine("  1. Octokit");
    Console.WriteLine("  2. HttpClient (raw HTTPS)");
    return ReadChoice(2, "client") switch
    {
        1 => GitHubClientKind.Octokit,
        2 => GitHubClientKind.Http,
        _ => GitHubClientKind.Octokit
    };
}

static int ReadChoice(int max, string label)
{
    while (true)
    {
        Console.Write($"Select {label} (1-{max}): ");
        if (int.TryParse(Console.ReadLine(), out var n) && n >= 1 && n <= max)
            return n;
        Console.WriteLine("Invalid selection.");
    }
}

static string FormatRepo(GitHubRepository repo)
{
    var visibility = repo.Private ? "private" : "public";
    var lang = string.IsNullOrWhiteSpace(repo.Language) ? "n/a" : repo.Language;
    var updated = repo.UpdatedAt.LocalDateTime.ToString("yyyy-MM-dd");
    return $"{repo.FullName}  [{visibility}, {lang}, updated {updated}]";
}
