using System.Text.Json.Serialization;

namespace GithubConnection.Services.GitHub;

public sealed partial class HttpGitHubApi
{
    private sealed class GitHubBranchDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("protected")]
        public bool Protected { get; set; }
    }
}
