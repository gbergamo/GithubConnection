using System.Diagnostics;
using System.Xml.Linq;

namespace GithubConnection.Services.Runners;

public static class DotNetRunner
{
    public static async Task RunAsync(string repoPath)
    {
        var projects = FindRunnableProjects(repoPath).ToList();
        if (projects.Count == 0)
            throw new InvalidOperationException("No runnable .NET projects (.csproj with OutputType Exe/WinExe) found.");

        string projectPath;
        if (projects.Count == 1)
        {
            projectPath = projects[0];
            Console.WriteLine($"Found project {Relative(repoPath, projectPath)}");
        }
        else
        {
            Console.WriteLine("Multiple projects found:");
            for (var i = 0; i < projects.Count; i++)
                Console.WriteLine($"  {i + 1}. {Relative(repoPath, projects[i])}");

            projectPath = projects[ReadChoice(projects.Count) - 1];
        }

        Console.WriteLine($"Running: dotnet run --project {Relative(repoPath, projectPath)}");
        Console.WriteLine();

        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            ArgumentList = { "run", "--project", projectPath },
            WorkingDirectory = Path.GetDirectoryName(projectPath)!,
            UseShellExecute = false
        };

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start dotnet. Is the .NET SDK installed?");

        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
            Console.WriteLine($"Process exited with code {process.ExitCode}");
    }

    private static int ReadChoice(int max)
    {
        while (true)
        {
            Console.Write($"Select project (1-{max}): ");
            if (int.TryParse(Console.ReadLine(), out var n) && n >= 1 && n <= max)
                return n;
            Console.WriteLine("Invalid selection.");
        }
    }

    private static IEnumerable<string> FindRunnableProjects(string repoPath)
    {
        foreach (var csproj in Directory.EnumerateFiles(repoPath, "*.csproj", SearchOption.AllDirectories))
        {
            if (IsRunnableProject(csproj))
                yield return csproj;
        }
    }

    private static bool IsRunnableProject(string csprojPath)
    {
        try
        {
            var doc = XDocument.Load(csprojPath);
            var outputType = doc.Descendants("OutputType").FirstOrDefault()?.Value;

            if (string.IsNullOrWhiteSpace(outputType))
            {
                var sdk = doc.Root?.Attribute("Sdk")?.Value ?? string.Empty;
                return sdk.Equals("Microsoft.NET.Sdk", StringComparison.OrdinalIgnoreCase)
                       || sdk.StartsWith("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase)
                       || sdk.Contains("Worker", StringComparison.OrdinalIgnoreCase);
            }

            return outputType.Equals("Exe", StringComparison.OrdinalIgnoreCase)
                   || outputType.Equals("WinExe", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static string Relative(string root, string path) =>
        Path.GetRelativePath(root, path);
}
