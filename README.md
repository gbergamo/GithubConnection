# GithubConnection

.NET console app that connects to GitHub, lists repositories, clones the one you select, and runs it with `dotnet run`.

Assumes selected repositories are .NET projects.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (targets `net11.0`)
- [Git](https://git-scm.com/) on `PATH`
- Either a Personal Access Token **or** a GitHub App (App ID, Client ID, private key)

## Auth setup

Credentials live in `Services/GitHub/GitHubAuth.cs`.

### Personal Access Token (options 1–2)

Set `Token`.

**Classic PAT:** `repo` scope.

**Fine-grained PAT:**

- Repository access: All repositories (or the ones you need)
- Permissions: **Contents** (Read), **Metadata** (Read)

### GitHub App (option 3)

1. Create a GitHub App (or use an existing one)
2. Set in `GitHubAuth.cs`:
   - `AppId` — numeric App ID
   - `ClientId` — Client ID (`Iv1....`); used as JWT `iss` when set
   - Put the downloaded `.pem` in the `Credentials/` folder (any `*.pem` works; `github-app.pem` is preferred)
3. `Credentials/*.pem` is gitignored and copied to the build output when present.
4. Install the app on the org/user accounts whose repos you want to see
5. Grant the app at least **Metadata: Read** and **Contents: Read** on repositories

Flow for option 3:

1. Build an RS256 JWT (`GitHubAppJwt`) signed with the app private key
2. `GET /app/installations` — all installations of this app
3. For each installation, `POST /app/installations/{id}/access_tokens`
4. `GET /installation/repositories` — repos that installation can access
5. Aggregate and list them; clone uses the installation token

## Run

```bash
dotnet run
```

Choose a client:

1. **Octokit** — PAT via Octokit
2. **HttpClient** — PAT via raw HTTPS
3. **GitHub App** — App ID / Client ID + JWT, repos from all installations

Then pick a repository by number, choose a branch, clone under `./clones/<repo-name>`, and run the .NET project.

## Project layout

```
Program.cs
Models/
  GitHubRepository.cs
  GitHubClientKind.cs
Services/
  GitHub/
    GitHubAuth.cs                 # PAT + App ID / Client ID / key path
    GitHubAppJwt.cs               # RS256 JWT for GitHub Apps
    GitHubRepoService.cs
    GitCloneService.cs
    Interfaces/
      IGitHubApi.cs
    Factory/
      GitHubApiFactory.cs
    Providers/
      OctokitGitHubApi.cs
      HttpGitHubApi.cs
      GitHubAppApi.cs
  Runners/
    DotNetRunner.cs
```

## Notes

- All clients implement `IGitHubApi` and are created by `GitHubApiFactory`
- Console I/O uses plain `System.Console`
- Clones are stored under `clones/` (gitignored)
- Keep `*.pem` private keys out of git (ignored)
- Do not commit real tokens or private keys if you share this repository
