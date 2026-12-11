namespace GithubConnection.Models;

public sealed class GitHubBranch
{
    public required string Name { get; init; }
    public bool IsProtected { get; init; }
}
