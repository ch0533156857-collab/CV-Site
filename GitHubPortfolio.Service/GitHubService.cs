using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly IMemoryCache _cache;

        public GitHubService(IOptions<GitHubOptions> options, IMemoryCache cache)
        {
            var opts = options.Value;

            _client = new GitHubClient(new ProductHeaderValue("MyApp"))
            {
                Credentials = new Credentials(opts.Token)
            };

            _cache = cache;
        }

        // ==========================
        // 1) רשימת ריפוזיטוריז למשתמש
        // ==========================
        public async Task<List<RepositoryDto>> GetUserRepositoriesAsync(string username)
        {
            string cacheKey = $"repos_{username}";

            if (_cache.TryGetValue(cacheKey, out List<RepositoryDto> cachedRepos))
                return cachedRepos;

            var repos = await _client.Repository.GetAllForUser(username);
            var list = new List<RepositoryDto>();

            foreach (var repo in repos)
            {
                var commits = await _client.Repository.Commit.GetAll(repo.Owner.Login, repo.Name);
                var pulls = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name);
                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);

                list.Add(new RepositoryDto
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    Stars = repo.StargazersCount,
                    PullRequests = pulls.Count,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = commits.FirstOrDefault()?.Commit.Author.Date ?? DateTimeOffset.MinValue
                });
            }

            _cache.Set(cacheKey, list, TimeSpan.FromMinutes(5));
            return list;
        }

        // ==========================
        // 2) כל השפות בריפוזיטוריז למשתמש
        // ==========================
        public async Task<Dictionary<string, int>> GetUserLanguagesAsync(string username)
        {
            string cacheKey = $"langs_{username}";

            if (_cache.TryGetValue(cacheKey, out Dictionary<string, int> cachedLangs))
                return cachedLangs;

            var repos = await _client.Repository.GetAllForUser(username);
            var dict = new Dictionary<string, int>();

            foreach (var repo in repos)
            {
                var langs = await _client.Repository.GetAllLanguages(repo.Id);

                foreach (var lang in langs)
                {
                    if (!dict.ContainsKey(lang.Name))
                        dict[lang.Name] = 0;

                    dict[lang.Name] += (int)lang.NumberOfBytes;
                }
            }

            _cache.Set(cacheKey, dict, TimeSpan.FromMinutes(5));
            return dict;
        }

        // ==========================
        // BONUS: חיפוש ריפוזיטוריז
        // ==========================
        public async Task<List<RepositoryDto>> SearchRepositoriesAsync(string repoName = null, string language = null, string username = null)
        {
            var query = "";
            if (!string.IsNullOrEmpty(repoName))
                query += repoName + " ";

            if (!string.IsNullOrEmpty(language))
                query += "language:" + language + " ";

            var request = new SearchRepositoriesRequest(query);

            if (!string.IsNullOrEmpty(username))
                request.User = username;

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(repo => new RepositoryDto
            {
                Name = repo.Name,
                Url = repo.HtmlUrl,
                Stars = repo.StargazersCount,
                PullRequests = 0,
                Languages = new List<string>(),
                LastCommit = repo.UpdatedAt
            }).ToList();
        }
        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            string cacheKey = "portfolio_cache";

            if (_cache.TryGetValue(cacheKey, out List<RepositoryDto> cachedPortfolio))
            {
                // בדיקה אם יש עדכון ב-GitHub
                var user = await _client.User.Current();
                var repos = await _client.Repository.GetAllForUser(user.Login);

                var latestCommitDate = repos
                    .SelectMany(r => _client.Repository.Commit.GetAll(r.Owner.Login, r.Name).Result)
                    .Select(c => c.Commit.Author.Date)
                    .OrderByDescending(d => d)
                    .FirstOrDefault();

                var cachedLastCommit = cachedPortfolio.Max(r => r.LastCommit);

                if (latestCommitDate <= cachedLastCommit)
                {
                    // אין עדכונים חדשים, מחזירים מה-cache
                    return cachedPortfolio;
                }

                // אם יש עדכון, נמשיך לטעון מחדש
            }

            // טעינה רגילה
            var userInfo = await _client.User.Current();
            var repositories = await _client.Repository.GetAllForUser(userInfo.Login);

            var portfolio = new List<RepositoryDto>();

            foreach (var repo in repositories)
            {
                var commits = await _client.Repository.Commit.GetAll(repo.Owner.Login, repo.Name);
                var pulls = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name);
                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);

                portfolio.Add(new RepositoryDto
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    Stars = repo.StargazersCount,
                    PullRequests = pulls.Count,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = commits.FirstOrDefault()?.Commit.Author.Date ?? DateTimeOffset.MinValue
                });
            }

            _cache.Set(cacheKey, portfolio, TimeSpan.FromMinutes(5));
            return portfolio;
        }


    }
}







