# GithubConnection

.NET console app that authenticates as a **GitHub App** (App ID / Client ID + private key PEM), lists repositories from all app installations, lets you pick a repo and branch, clones it, and runs it with `dotnet run`.

Assumes selected repositories are .NET projects.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (targets `net11.0`)
- [Git](https://git-scm.com/) on `PATH`
- A GitHub App with a private key (`.pem`)

## Setup

1. Set in `Services/GitHub/GitHubAuth.cs`:
   - `AppId` — numeric App ID
   - `ClientId` — Client ID (`Iv1....`); used as JWT `iss` when set
2. Put the downloaded `.pem` in the `Credentials/` folder (any `*.pem` works; `github-app.pem` is preferred)
3. Install the app on the org/user accounts whose repos you want to see
4. Grant at least **Metadata: Read** and **Contents: Read**

`Credentials/*.pem` is gitignored and copied to the build output when present.

## Run

```bash
dotnet run
```

## Flow

1. Build an RS256 JWT from the PEM (`GitHubAppJwt`)
2. List all app installations
3. Create an installation token per install and collect repositories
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
  GitHub/
    GitHubAuth.cs                 # App ID / Client ID / Credentials folder
    GitHubAppJwt.cs               # RS256 JWT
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
Credentials/
  *.pem                           # GitHub App private key (gitignored)
```

## Notes

- Console I/O uses plain `System.Console`
- Clones are stored under `clones/` (gitignored)
- Do not commit real private keys if you share this repository
