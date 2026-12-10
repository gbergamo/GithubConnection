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

1. Authenticates with GitHub using the token in `GitHubAuth.cs`
2. Lists your repositories (newest updates first)
3. Asks you to pick one by number
4. Clones it into `./clones/<repo-name>` (or reuses an existing clone)
5. Finds runnable `.csproj` files and runs `dotnet run`
   - If several projects exist, you pick which one to run

## Project layout

```
Program.cs                     # Main flow
Services/
  GitHubAuth.cs                # Token + Octokit client
  GitHubRepoService.cs         # List repositories
  GitCloneService.cs           # git clone
  DotNetRunner.cs              # Find and run .NET projects
```

## Notes

- Clones are stored under `clones/` (gitignored)
- Only Octokit is used for the GitHub API; console I/O is plain `System.Console`
- Do not commit real tokens if you share this repository publicly
