using System.Text.Json.Serialization;

namespace GithubConnection.Services.GitHub;

public sealed partial class HttpGitHubApi
{
    private sealed class GitHubUserDto
    {
        [JsonPropertyName("login")]
        public string Login { get; set; } = string.Empty;
    }
}
