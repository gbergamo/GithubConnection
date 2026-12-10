using Octokit;

namespace GithubConnection.Services;

public static class GitHubAuth
{
    public static async Task<(GitHubClient Client, string Token)> CreateClientAsync()
    {
        var token = "***************";

        var client = new GitHubClient(new ProductHeaderValue("GithubConnection"))
        {
            Credentials = new Credentials(token)
        };

        var user = await client.User.Current();
        Console.WriteLine($"Authenticated as {user.Login}");
        return (client, token);
    }
}
