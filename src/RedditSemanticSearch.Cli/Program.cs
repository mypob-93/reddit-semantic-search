using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using RedditSemanticSearch.Cli.Services;
using RedditSemanticSearch.Common.Configuration;
using RedditSemanticSearch.Common.Services;

// Setup host with DI
var builder = Host.CreateApplicationBuilder(args);

// Bind configuration sections
builder.Services.AddOptions<OllamaSettings>()
    .Bind(builder.Configuration.GetSection(OllamaSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<QdrantSettings>()
    .Bind(builder.Configuration.GetSection(QdrantSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Build temporary service provider to get settings for service registration
var tempProvider = builder.Services.BuildServiceProvider();
var ollamaSettings = tempProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
var qdrantSettings = tempProvider.GetRequiredService<IOptions<QdrantSettings>>().Value;

// Register Embedding Service (Ollama implementation)
builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client =>
{
    client.BaseAddress = new Uri(ollamaSettings.BaseUrl);
    client.Timeout = TimeSpan.FromMinutes(2);
});

// Register Qdrant client
builder.Services.AddSingleton(_ => new QdrantClient(
    host: qdrantSettings.Host,
    port: qdrantSettings.Port,
    https: qdrantSettings.UseHttps,
    apiKey: string.IsNullOrEmpty(qdrantSettings.ApiKey) ? null : qdrantSettings.ApiKey));

// Register Vector Database Service (Qdrant implementation)
builder.Services.AddSingleton<IVectorDatabaseService, QdrantVectorDatabaseService>();

// Register Search Service
builder.Services.AddSingleton<ISearchService, SearchService>();

var host = builder.Build();

// Execute
using var scope = host.Services.CreateScope();
var searchService = scope.ServiceProvider.GetRequiredService<ISearchService>();
var ollamaOpts = scope.ServiceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
var qdrantOpts = scope.ServiceProvider.GetRequiredService<IOptions<QdrantSettings>>().Value;

Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine("?          Reddit Semantic Search - Search Console             ?");
Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine();
Console.WriteLine($"?? Embedding Provider: Ollama ({ollamaOpts.BaseUrl})");
Console.WriteLine($"?? Vector DB Provider: Qdrant ({qdrantOpts.Host}:{qdrantOpts.Port})");
Console.WriteLine($"?? Collection: {qdrantOpts.CollectionName}");
Console.WriteLine($"?? Model: {ollamaOpts.EmbeddingModel}");
Console.WriteLine();

while (true)
{
    Console.Write("?? Enter search query (or 'exit' to quit): ");
    var query = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(query))
        continue;

    if (query.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("?? Goodbye!");
        break;
    }

    try
    {
        Console.WriteLine();
        Console.WriteLine("? Searching...");
        
        var results = await searchService.SearchAsync(query);

        Console.WriteLine();
        Console.WriteLine($"?? Found {results.Count} results:");
        Console.WriteLine("?????????????????????????????????????????????????????????????????");

        foreach (var result in results)
        {
            Console.WriteLine($"  Score: {result.Score:F4}");
            
            if (result.Title is not null)
                Console.WriteLine($"  Title: {result.Title}");
            
            if (result.Subreddit is not null)
                Console.WriteLine($"  Subreddit: r/{result.Subreddit}");
            
            if (result.Author is not null)
                Console.WriteLine($"  Author: u/{result.Author}");
            
            if (result.Url is not null)
                Console.WriteLine($"  URL: {result.Url}");

            Console.WriteLine("?????????????????????????????????????????????????????????????????");
        }

        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"? Error: {ex.Message}");
        Console.WriteLine();
    }
}
