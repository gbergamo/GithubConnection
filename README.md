# GithubConnection

.NET console app that connects to your GitHub account, lists repositories, clones the one you select, and runs it with `dotnet run`.

Assumes selected repositories are .NET projects.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (project targets `net11.0`)
- [Git](https://git-scm.com/) available on `PATH`
- A GitHub Personal Access Token with access to your repositories

## Token permissions

**Classic PAT:** enable the `repo` scope (list + clone private and public repos).

**Fine-grained PAT:**

- Repository access: All repositories (or the ones you need)
- Permissions: **Contents** (Read), **Metadata** (Read)

Put the token in `Services/GitHubAuth.cs`.

## Run

```bash
dotnet run
```

## What it does

1. Chooses Octokit or raw HttpClient via the factory
2. Authenticates with the token in `GitHubAuth.cs`
3. Lists your repositories (newest updates first)
4. Asks you to pick one by number
5. Clones it into `./clones/<repo-name>` (or reuses an existing clone)
6. Finds runnable `.csproj` files and runs `dotnet run`
   - If several projects exist, you pick which one to run

## GitHub clients

At startup you choose how to talk to the GitHub API:

1. **Octokit** — official .NET GitHub library
2. **HttpClient** — plain HTTPS calls to `https://api.github.com`

Both are created through `GitHubApiFactory` and implement `IGitHubApi`.

## Project layout

```
Program.cs
Models/
  GitHubRepository.cs
Services/
  GitHubAuth.cs                # Hardcoded token
  GitHubRepoService.cs         # List repositories via IGitHubApi
  GitCloneService.cs           # git clone
  DotNetRunner.cs              # Find and run .NET projects
  GitHub/
    IGitHubApi.cs
    GitHubClientKind.cs
    GitHubApiFactory.cs
    OctokitGitHubApi.cs
    HttpGitHubApi.cs
```

## Notes

- Clones are stored under `clones/` (gitignored)
- Console I/O is plain `System.Console`
- Do not commit real tokens if you share this repository publicly
