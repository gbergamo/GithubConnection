using GithubConnection.Services;
using Octokit;

var clonesRoot = Path.Combine(Environment.CurrentDirectory, "clones");

Console.WriteLine("GithubConnection — clone & run a .NET repo from your account");
Console.WriteLine();

try
{
    var (client, token) = await GitHubAuth.CreateClientAsync();
    var repoService = new GitHubRepoService(client);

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
    var selected = repos[ReadChoice(repos.Count) - 1];
    Console.WriteLine($"Selected {selected.FullName}");

    var cloneService = new GitCloneService(token);
    var localPath = await cloneService.CloneAsync(selected, clonesRoot);

    await DotNetRunner.RunAsync(localPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}

static int ReadChoice(int max)
{
    while (true)
    {
        Console.Write($"Select repository (1-{max}): ");
        if (int.TryParse(Console.ReadLine(), out var n) && n >= 1 && n <= max)
            return n;
        Console.WriteLine("Invalid selection.");
    }
}

static string FormatRepo(Repository repo)
{
    var visibility = repo.Private ? "private" : "public";
    var lang = string.IsNullOrWhiteSpace(repo.Language) ? "n/a" : repo.Language;
    var updated = repo.UpdatedAt.LocalDateTime.ToString("yyyy-MM-dd");
    return $"{repo.FullName}  [{visibility}, {lang}, updated {updated}]";
}
