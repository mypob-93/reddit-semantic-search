using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RedditSemanticSearch.Collector.Services;
using RedditSemanticSearch.Common.Configuration;
using RedditSemanticSearch.Common.Data;
using RedditSemanticSearch.Common.Repositories;

// Setup host with DI
var builder = Host.CreateApplicationBuilder(args);



// Bind configuration sections
builder.Services.AddOptions<RedditSettings>()
    .Bind(builder.Configuration.GetSection(RedditSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("ConnectionStrings:PostgreSQL is required in appsettings.json");

// Register DbContext with PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register repositories
builder.Services.AddScoped<IRedditPostRepository, RedditPostRepository>();

// Register HttpClient for Reddit API
builder.Services.AddHttpClient<IRedditFetcherService, RedditFetcherService>(client =>
{
    client.BaseAddress = new Uri("https://www.reddit.com");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("RedditSemanticSearch/1.0");
});

// Register services
builder.Services.AddScoped<IPostStorageService, PostStorageService>();
builder.Services.AddScoped<ICollectorService, CollectorService>();

var host = builder.Build();

// Execute
using var scope = host.Services.CreateScope();
var collectorService = scope.ServiceProvider.GetRequiredService<ICollectorService>();
var redditSettings = scope.ServiceProvider.GetRequiredService<IOptions<RedditSettings>>().Value;

Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine("?            Reddit Semantic Search - Collector                ?");
Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine();
Console.WriteLine($"?? Subreddit: r/{redditSettings.Subreddit}");
Console.WriteLine($"?? Posts to fetch: {redditSettings.PostCount}");
Console.WriteLine();

try
{
    Console.WriteLine("?? Ensuring database exists...");
    await collectorService.InitializeDatabaseAsync();
    Console.WriteLine("? Database ready!");
    Console.WriteLine();

    Console.WriteLine($"?? Fetching {redditSettings.PostCount} posts from r/{redditSettings.Subreddit}...");
    Console.WriteLine();

    var result = await collectorService.FetchAndStorePostsAsync(redditSettings.Subreddit, redditSettings.PostCount);

    Console.WriteLine();
    Console.WriteLine($"? Done! Stored {result.StoredCount} new posts.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"? Error fetching from Reddit: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"? Error: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
}
