using System.Diagnostics;
using GithubConnection.Models;

namespace GithubConnection.Services.GitHub;

public sealed class GitCloneService(string token)
{
    public async Task<string> CloneAsync(GitHubRepository repository, string clonesRoot)
    {
        Directory.CreateDirectory(clonesRoot);

        var targetPath = Path.Combine(clonesRoot, repository.Name);
        if (Directory.Exists(targetPath))
        {
            Console.Write($"Folder '{targetPath}' already exists. Use existing clone? [Y/n]: ");
            var answer = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(answer) || answer.Equals("y", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return targetPath;
            }

            Directory.Delete(targetPath, recursive: true);
        }

        Console.WriteLine($"Cloning {repository.FullName}...");

        var cloneUrl = BuildAuthenticatedCloneUrl(repository.CloneUrl, token);
        var psi = new ProcessStartInfo
        {
            FileName = "git",
            ArgumentList = { "clone", cloneUrl, targetPath },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start git. Is git installed and on PATH?");

        var stderr = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"git clone failed:\n{stderr}");

        Console.WriteLine($"Cloned to {targetPath}");
        return targetPath;
    }

    private static string BuildAuthenticatedCloneUrl(string cloneUrl, string token)
    {
        var uri = new Uri(cloneUrl);
        var builder = new UriBuilder(uri)
        {
            UserName = "x-access-token",
            Password = token
        };
        return builder.Uri.ToString();
    }
}
