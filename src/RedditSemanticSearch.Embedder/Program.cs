using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using RedditSemanticSearch.Common.Configuration;
using RedditSemanticSearch.Common.Data;
using RedditSemanticSearch.Common.Repositories;
using RedditSemanticSearch.Common.Services;
using RedditSemanticSearch.Embedder.Services;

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

builder.Services.AddOptions<ProcessingSettings>()
    .Bind(builder.Configuration.GetSection(ProcessingSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? throw new InvalidOperationException("ConnectionStrings:PostgreSQL is required in appsettings.json");

// Build temporary service provider to get settings for service registration
var tempProvider = builder.Services.BuildServiceProvider();
var ollamaSettings = tempProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
var qdrantSettings = tempProvider.GetRequiredService<IOptions<QdrantSettings>>().Value;

// Register DbContext for PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register repositories
builder.Services.AddScoped<IRedditPostRepository, RedditPostRepository>();

// Register Embedding Service (Ollama implementation)
builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client =>
{
    client.BaseAddress = new Uri(ollamaSettings.BaseUrl);
    client.Timeout = TimeSpan.FromMinutes(5);
});

// Register Qdrant client
builder.Services.AddScoped(_ => new QdrantClient(
    host: qdrantSettings.Host,
    port: qdrantSettings.Port,
    https: qdrantSettings.UseHttps,
    apiKey: string.IsNullOrEmpty(qdrantSettings.ApiKey) ? null : qdrantSettings.ApiKey));

// Register Vector Database Service (Qdrant implementation)
builder.Services.AddScoped<IVectorDatabaseService, QdrantVectorDatabaseService>();

// Register application services
builder.Services.AddScoped<IEmbedderService, EmbedderService>();
builder.Services.AddScoped<IEmbeddingProcessorService, EmbeddingProcessorService>();

var host = builder.Build();

// Execute
using var scope = host.Services.CreateScope();
var embeddingProcessorService = scope.ServiceProvider.GetRequiredService<IEmbeddingProcessorService>();
var ollamaOpts = scope.ServiceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
var qdrantOpts = scope.ServiceProvider.GetRequiredService<IOptions<QdrantSettings>>().Value;
var processingOpts = scope.ServiceProvider.GetRequiredService<IOptions<ProcessingSettings>>().Value;

Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine("?            Reddit Semantic Search - Embedder                 ?");
Console.WriteLine("????????????????????????????????????????????????????????????????");
Console.WriteLine();
Console.WriteLine($"?? Embedding Provider: Ollama ({ollamaOpts.BaseUrl})");
Console.WriteLine($"?? Vector DB Provider: Qdrant ({qdrantOpts.Host}:{qdrantOpts.Port})");
Console.WriteLine($"?? Model: {ollamaOpts.EmbeddingModel}");
Console.WriteLine($"?? Collection: {qdrantOpts.CollectionName}");
Console.WriteLine($"?? Batch Size: {processingOpts.BatchSize}");
Console.WriteLine();

try
{
    Console.WriteLine("?? Initializing embedder service...");
    await embeddingProcessorService.InitializeAsync();
    Console.WriteLine("? Initialization complete!");
    Console.WriteLine();

    var totalProcessed = await embeddingProcessorService.ProcessUnprocessedPostsAsync(processingOpts.BatchSize);

    Console.WriteLine();
    Console.WriteLine($"???????????????????????????????????????????????????????????????");
    Console.WriteLine($"? Processing Complete! Total posts embedded: {totalProcessed}");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"? Error connecting to Ollama: {ex.Message}");
    Console.WriteLine("Make sure Ollama is running and the embedding model is pulled.");
    Console.WriteLine($"Run: docker exec -it semantic-search-ollama ollama pull {ollamaOpts.EmbeddingModel}");
}
catch (Exception ex)
{
    Console.WriteLine($"? Error: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
}
