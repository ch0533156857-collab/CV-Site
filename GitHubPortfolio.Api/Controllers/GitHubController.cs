using GitHubPortfolio.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _service;

    public GitHubController(IGitHubService service)
    {
        _service = service;
    }

    // ==========================
    // 1) רשימת ריפוזיטוריז למשתמש
    // ==========================
    [HttpGet("repos/{username}")]
    public async Task<IActionResult> GetUserRepositories(string username)
    {
        var result = await _service.GetUserRepositoriesAsync(username);
        return Ok(result);
    }

    // ==========================
    // 2) כל השפות שהמשתמש משתמש בהן
    // ==========================
    [HttpGet("languages/{username}")]
    public async Task<IActionResult> GetUserLanguages(string username)
    {
        var result = await _service.GetUserLanguagesAsync(username);
        return Ok(result);
    }

    // ==========================
    // 3) חיפוש ריפוזיטוריז
    // ==========================
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? repoName = null,
        [FromQuery] string? language = null,
        [FromQuery] string? username = null)
    {
        // אם כל הפרמטרים null או ריקים, אפשר להחזיר רשימה ריקה
        if (string.IsNullOrWhiteSpace(repoName) &&
            string.IsNullOrWhiteSpace(language) &&
            string.IsNullOrWhiteSpace(username))
        {
            return Ok(new List<RepositoryDto>());
        }

        var result = await _service.SearchRepositoriesAsync(repoName, language, username);
        return Ok(result);
    }

    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio()
    {
        var result = await _service.GetPortfolioAsync();
        return Ok(result);
    }
}

