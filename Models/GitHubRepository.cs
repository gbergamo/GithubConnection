namespace GithubConnection.Models;

public sealed class GitHubRepository
{
    public required string Name { get; init; }
    public required string FullName { get; init; }
    public required string CloneUrl { get; init; }
    public required bool Private { get; init; }
    public string? Language { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Installation access token when listed via a GitHub App. Used for git clone.
    /// </summary>
    public string? AccessToken { get; init; }
}
