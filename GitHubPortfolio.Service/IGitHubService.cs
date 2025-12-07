using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryDto>> GetUserRepositoriesAsync(string username);
        Task<Dictionary<string, int>> GetUserLanguagesAsync(string username);
        Task<List<RepositoryDto>> SearchRepositoriesAsync(
            string repoName = null,
            string language = null,
            string username = null
        );
        Task<List<RepositoryDto>> GetPortfolioAsync();
    }



    //Task<IReadOnlyList<Repository>> GetUserRepositoriesAsync(string username);
    //Task<IReadOnlyList<Repository>> SearchPublicRepositoriesAsync(SearchRepositoriesRequest request);

    //Task<int> GetUserFollowersAsync(string username);

    //Task<List<Repository>> SearchRepositoriesInCSharp();

    //Task<IReadOnlyList<Repository>> SearchPublicRepositoriesAsync(
    //    string term,
    //    string language,
    //    string username = null);

    //Task<int> GetUserPublicRepositories(string userName);

    //Task<IReadOnlyList<Repository>> GetUserRepos();

    //Task<IReadOnlyList<Activity>> GetUserActivities(string userName);
}



