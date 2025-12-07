using GitHubPortfolio.Service;
using Microsoft.Extensions.Options;
using Octokit;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Options
// =======================
builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection("GitHub")
);

// =======================
// In-Memory Cache
// =======================
builder.Services.AddMemoryCache();

// =======================
// GitHubClient DI
// =======================
builder.Services.AddScoped<GitHubClient>(sp =>
{
    var options = sp.GetRequiredService<IOptions<GitHubOptions>>().Value;
    return new GitHubClient(new ProductHeaderValue("MyApp"))
    {
        Credentials = new Credentials(options.Token)
    };
});

// =======================
// Services + Decorator
// =======================
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, GitHubServiceCachingDecorator>();

// =======================
// Controllers + Swagger
// =======================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =======================
// Build & Configure App
// =======================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
