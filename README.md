# 🗂️ GitHub Portfolio Manager

A .NET 8 Web API that connects to GitHub and exposes a developer's portfolio data — repositories, languages, pull requests, and commit history — through a clean REST API.

Built with a layered architecture, Decorator pattern for caching, and the Octokit library for GitHub integration.

## 🛠️ Tech Stack

- **Language:** C#, .NET 8
- **Architecture:** Web API + Class Library (2-project solution)
- **GitHub Integration:** [Octokit.net](https://github.com/octokit/octokit.net)
- **Caching:** In-Memory Cache with Decorator pattern via [Scrutor](https://github.com/khellang/Scrutor)
- **Config:** Options Pattern + `secrets.json` for secure token management
- **Docs:** Swagger / OpenAPI

## ✨ Features

- **Personal portfolio endpoint** — returns all repos with languages, stars, pull requests, last commit date, and site URL
- **Smart cache invalidation** — checks for new GitHub activity before returning cached data instead of relying on a fixed TTL
- **Public repository search** — filter by repo name, language, and/or username
- **User languages breakdown** — aggregates language usage across all repositories

## 📋 API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/github/portfolio` | Get your personal portfolio with full repo details |
| GET | `/api/github/repos/{username}` | Get all repos for any GitHub user |
| GET | `/api/github/languages/{username}` | Get language usage breakdown for a user |
| GET | `/api/github/search` | Search public repos by name, language, and/or username |

## 🚀 Run Locally

### 1. Set up secrets

```bash
dotnet user-secrets set "GitHub:Token" "your_github_token"
dotnet user-secrets set "GitHub:Username" "your_github_username"
```

### 2. Run the API

```bash
dotnet restore
dotnet run --project GitHubPortfolio.Api
```

Swagger UI available at: `https://localhost:7154/swagger`

## 📁 Project Structure

```
CV-Site/
├── GitHubPortfolio.Api/
│   ├── Controllers/
│   │   └── GitHubController.cs     # 4 REST endpoints
│   └── Program.cs                  # DI setup, Decorator registration, Swagger
├── GitHubPortfolio.Service/
│   ├── IGitHubService.cs           # Service interface
│   ├── GitHubService.cs            # Octokit integration + caching logic
│   ├── GitHubServiceCachingDecorator.cs  # Decorator pattern via Scrutor
│   ├── RepositoryDto.cs            # Data transfer object
│   └── GitHubOptions.cs            # Typed config (Options Pattern)
└── GitHubPortfolioManager.sln
```

## 🏛️ Architecture Highlights

- **Decorator Pattern** — `GitHubServiceCachingDecorator` wraps `GitHubService` transparently via Scrutor DI, keeping caching logic completely separate from business logic
- **Smart Cache** — `GetPortfolio` checks the latest GitHub activity date before returning cached data, ensuring freshness without unnecessary API calls
- **Secure Config** — GitHub token stored in `secrets.json` during development, never committed to source control
