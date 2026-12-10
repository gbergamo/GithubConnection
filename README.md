# GithubConnection

.NET console app that connects to your GitHub account, lists repositories, clones the one you select, and runs it with `dotnet run`.

Assumes selected repositories are .NET projects.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (targets `net11.0`)
- [Git](https://git-scm.com/) on `PATH`
- A GitHub Personal Access Token with access to your repositories

## Token setup

Put your token in `Services/GitHub/GitHubAuth.cs`.

**Classic PAT:** `repo` scope (list + clone private and public repos).

**Fine-grained PAT:**

- Repository access: All repositories (or the ones you need)
- Permissions: **Contents** (Read), **Metadata** (Read)

## Run

```bash
dotnet run
```

At startup, choose the GitHub API client:

1. **Octokit** — official .NET GitHub library
2. **HttpClient** — plain HTTPS to `https://api.github.com`

Then pick a repository by number. The app clones it under `./clones/<repo-name>` and runs the .NET project.

## Flow

1. Choose Octokit or HttpClient via `GitHubApiFactory`
2. Authenticate with the token in `GitHubAuth`
3. List your repositories (newest updates first)
4. Select one by number
5. Clone into `./clones/<repo-name>` (or reuse an existing clone)
6. Find runnable `.csproj` files and `dotnet run`
   - If several projects exist, pick which one to run

## Project layout

```
Program.cs
Models/
  GitHubRepository.cs
  GitHubClientKind.cs
Dto/
  GitHubUserDto.cs
  GitHubRepoDto.cs
Services/
  GitHub/
    GitHubAuth.cs                 # Hardcoded token
    GitHubRepoService.cs          # List repositories via IGitHubApi
    GitCloneService.cs            # git clone
    Interfaces/
      IGitHubApi.cs
    Factory/
      GitHubApiFactory.cs
    Providers/
      OctokitGitHubApi.cs
      HttpGitHubApi.cs
  Runners/
    DotNetRunner.cs               # Find and run .NET projects
```

## Notes

- Both clients implement `IGitHubApi` and are created by `GitHubApiFactory`
- Console I/O uses plain `System.Console` (no UI packages)
- Clones are stored under `clones/` (gitignored)
- Do not commit real tokens if you share this repository publicly
