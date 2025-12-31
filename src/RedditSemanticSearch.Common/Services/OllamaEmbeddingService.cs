using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using RedditSemanticSearch.Common.Configuration;

namespace RedditSemanticSearch.Common.Services;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public OllamaEmbeddingService(HttpClient httpClient, IOptions<OllamaSettings> options)
    {
        _httpClient = httpClient;
        _model = options.Value.EmbeddingModel;
    }

    public async Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        return await GetEmbeddingAsync(text, isQuery: false, cancellationToken);
    }

    public async Task<float[]> GetEmbeddingAsync(string text, bool isQuery, CancellationToken cancellationToken = default)
    {
        // Truncate to stay within model context limit (~8k tokens for nomic-embed-text)
        const int maxChars = 6000;
        if (text.Length > maxChars)
        {
            Console.WriteLine($"  ? Text truncated from {text.Length} to {maxChars} chars");
            text = text[..maxChars];
        }

        // nomic-embed-text requires prefixes for proper semantic search
        var prefixedText = isQuery 
            ? $"search_query: {text}" 
            : $"search_document: {text}";
        
        var request = new OllamaEmbeddingRequest
        {
            Model = _model,
            Input = prefixedText
        };

        var response = await _httpClient.PostAsJsonAsync("/api/embed", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken);
        var embedding = result?.Embeddings?.FirstOrDefault() 
            ?? throw new InvalidOperationException("Failed to get embedding from Ollama");
        
        return embedding;
    }

    public async Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default)
    {
        var embeddings = new List<float[]>();
        foreach (var text in texts)
        {
            var embedding = await GetEmbeddingAsync(text, isQuery: false, cancellationToken);
            embeddings.Add(embedding);
        }
        return embeddings;
    }
}

internal class OllamaEmbeddingRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("input")]
    public string Input { get; set; } = string.Empty;
}

internal class OllamaEmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public float[][] Embeddings { get; set; } = [];

    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;
}
