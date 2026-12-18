using GithubConnection.Models;
using GithubConnection.Services.GitHub;
using GithubConnection.Services.GitHub.Factory;
using GithubConnection.Services.Runners;

var clonesRoot = Path.Combine(Environment.CurrentDirectory, "clones");

Console.WriteLine("GithubConnection — GitHub App via Azure Key Vault");
Console.WriteLine();

try
{
    var api = await GitHubApiFactory.CreateAsync();

    var login = await api.GetCurrentUserLoginAsync();
    Console.WriteLine($"Authenticated as {login}");

    var repoService = new GitHubRepoService(api);

    Console.WriteLine("Fetching repositories from app installations...");
    var repos = await repoService.ListRepositoriesAsync();

    if (repos.Count == 0)
    {
        Console.WriteLine("No repositories found.");
        return;
    }

    Console.WriteLine($"Found {repos.Count} repositories.");
    Console.WriteLine();

    for (var i = 0; i < repos.Count; i++)
        Console.WriteLine($"  {i + 1}. {FormatRepo(repos[i])}");

    Console.WriteLine();
    var selected = repos[ReadChoice(repos.Count, "repository") - 1];
    Console.WriteLine($"Selected {selected.FullName}");
    Console.WriteLine();

    Console.WriteLine("Fetching branches...");
    var branches = await repoService.ListBranchesAsync(selected);
    if (branches.Count == 0)
    {
        Console.WriteLine("No branches found for this repository.");
        return;
    }

    Console.WriteLine($"Found {branches.Count} branches.");
    Console.WriteLine();

    for (var i = 0; i < branches.Count; i++)
        Console.WriteLine($"  {i + 1}. {FormatBranch(branches[i])}");

    Console.WriteLine();
    var selectedBranch = branches[ReadChoice(branches.Count, "branch") - 1];
    Console.WriteLine($"Selected branch {selectedBranch.Name}");

    if (string.IsNullOrWhiteSpace(selected.AccessToken))
        throw new InvalidOperationException("Selected repository has no installation access token.");

    var cloneService = new GitCloneService(selected.AccessToken);
    var localPath = await cloneService.CloneAsync(selected, clonesRoot, selectedBranch.Name);

    await DotNetRunner.RunAsync(localPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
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

static string FormatBranch(GitHubBranch branch)
{
    var protectedLabel = branch.IsProtected ? "protected" : "unprotected";
    return $"{branch.Name}  [{protectedLabel}]";
}
