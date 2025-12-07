using GitHubPortfolio.Service;
using Microsoft.Extensions.Caching.Memory;

public class GitHubServiceCachingDecorator : IGitHubService
{
    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public GitHubServiceCachingDecorator(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<RepositoryDto>> GetUserRepositoriesAsync(string username)
    {
        string cacheKey = $"repos_{username}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _inner.GetUserRepositoriesAsync(username);
        });
    }

    public async Task<Dictionary<string, int>> GetUserLanguagesAsync(string username)
    {
        string cacheKey = $"langs_{username}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _inner.GetUserLanguagesAsync(username);
        });
    }

    public async Task<List<RepositoryDto>> SearchRepositoriesAsync(string repoName = null, string language = null, string username = null)
    {
        string cacheKey = $"search_{repoName}_{language}_{username}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _inner.SearchRepositoriesAsync(repoName, language, username);
        });
    }

    // ==========================
    // הפונקציה שחסרה
    // ==========================
    public async Task<List<RepositoryDto>> GetPortfolioAsync()
    {
        string cacheKey = $"portfolio_cache";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _inner.GetPortfolioAsync();
        });
    }
}












//using GitHubPortfolio.Service;
//using Microsoft.Extensions.Caching.Memory;

//public class GitHubServiceCachingDecorator : IGitHubService
//{
//    private readonly IGitHubService _inner;
//    private readonly IMemoryCache _cache;

//    public GitHubServiceCachingDecorator(IGitHubService inner, IMemoryCache cache)
//    {
//        _inner = inner;
//        _cache = cache;
//    }

//    public async Task<List<RepositoryDto>> GetUserRepositoriesAsync(string username)
//    {
//        string cacheKey = $"repos_{username}";
//        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
//        {
//            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
//            return await _inner.GetUserRepositoriesAsync(username);
//        });
//    }

//    public async Task<Dictionary<string, int>> GetUserLanguagesAsync(string username)
//    {
//        string cacheKey = $"langs_{username}";
//        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
//        {
//            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
//            return await _inner.GetUserLanguagesAsync(username);
//        });
//    }

//    public async Task<List<RepositoryDto>> SearchRepositoriesAsync(string repoName = null, string language = null, string username = null)
//    {
//        string cacheKey = $"search_{repoName}_{language}_{username}";
//        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
//        {
//            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
//            return await _inner.SearchRepositoriesAsync(repoName, language, username);
//        });
//    }

//    public async Task<List<RepositoryDto>> GetPortfolioAsync()
//    {
//        return await _cache.GetOrCreateAsync("portfolio_cache", async entry =>
//        {
//            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
//            return await _inner.GetPortfolioAsync();
//        });
//    }

//}
