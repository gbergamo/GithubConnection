# GithubConnection

.NET console app that loads **GitHub App** credentials (App ID, Client ID, private key PEM) from **Azure Key Vault**, lists repositories from all app installations, lets you pick a repo and branch, clones it, and runs it with `dotnet run`.

Assumes selected repositories are .NET projects.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (targets `net11.0`)
- [Git](https://git-scm.com/) on `PATH`
- Access to an Azure Key Vault (e.g. via `az login`, Visual Studio, or managed identity)
- A GitHub App installed on the accounts/orgs you want to access

## Azure Key Vault secrets

Create these secrets in your vault:

| Secret name | Value |
|-------------|--------|
| `github-app-id` | Numeric GitHub App ID |
| `github-client-id` | GitHub App Client ID (`Iv1....`) |
| `github-app-pem` | Full PEM private key (`-----BEGIN ... PRIVATE KEY-----`), or base64-encoded PEM |

Secret names are configurable in `Services/Azure/AzureKeyVaultSettings.cs`.

## Setup

1. Set the vault URI in `AzureKeyVaultSettings.VaultUri`, **or**:

```powershell
$env:AZURE_KEY_VAULT_URI = "https://my-vault.vault.azure.net/"
```

2. Sign in so `DefaultAzureCredential` can access the vault:

```powershell
az login
```

Your identity needs at least **Key Vault Secrets User** (get) on the vault.

3. Install the GitHub App on target accounts and grant **Metadata: Read** + **Contents: Read**.

## Run

```bash
dotnet run
```

## Flow

1. Load App ID, Client ID, and PEM from Azure Key Vault
2. Build an RS256 JWT (`GitHubAppJwt`)
3. List all app installations and their repositories
4. Select a repository
5. List branches and select one
6. Clone that branch into `./clones/<repo-name>`
7. Find runnable `.csproj` files and `dotnet run`

## Project layout

```
Program.cs
Models/
  GitHubRepository.cs
  GitHubBranch.cs
Services/
  Azure/
    AzureKeyVaultSettings.cs
    AzureKeyVaultCredentialStore.cs
  GitHub/
    GitHubAppCredentials.cs
    GitHubAppJwt.cs
    GitHubRepoService.cs
    GitCloneService.cs
    Interfaces/
      IGitHubApi.cs
    Factory/
      GitHubApiFactory.cs
    Providers/
      GitHubAppApi.cs
  Runners/
    DotNetRunner.cs
```

## Notes

- Auth to Key Vault uses `DefaultAzureCredential` (Azure CLI, VS, managed identity, etc.)
- Console I/O uses plain `System.Console`
- Clones are stored under `clones/` (gitignored)
