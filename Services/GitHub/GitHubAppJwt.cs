using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GithubConnection.Services.GitHub;

/// <summary>
/// Creates a short-lived RS256 JWT for GitHub App authentication.
/// See: https://docs.github.com/en/apps/creating-github-apps/authenticating-with-a-github-app/generating-a-json-web-token-jwt-for-a-github-app
/// </summary>
public static class GitHubAppJwt
{
    public static string Create(string issuer, string privateKeyPem, TimeSpan? lifetime = null)
    {
        var now = DateTimeOffset.UtcNow;
        // iat slightly in the past to absorb clock skew; exp must be <= 10 minutes from iat.
        var iat = now.AddSeconds(-60);
        var exp = iat.Add(lifetime ?? TimeSpan.FromMinutes(9));

        var headerJson = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["alg"] = "RS256",
            ["typ"] = "JWT"
        });

        var payloadJson = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["iat"] = iat.ToUnixTimeSeconds(),
            ["exp"] = exp.ToUnixTimeSeconds(),
            ["iss"] = issuer
        });

        var header = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        var payload = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
        var signingInput = $"{header}.{payload}";

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);

        var signature = rsa.SignData(
            Encoding.ASCII.GetBytes(signingInput),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        return $"{signingInput}.{Base64UrlEncode(signature)}";
    }

    private static string Base64UrlEncode(byte[] data) =>
        Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
