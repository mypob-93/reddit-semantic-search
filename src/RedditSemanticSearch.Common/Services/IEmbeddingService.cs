namespace RedditSemanticSearch.Common.Services;

/// <summary>
/// Generic interface for embedding services (Ollama, OpenAI, Azure OpenAI, etc.)
/// </summary>
public interface IEmbeddingService
{
    /// <summary>
    /// Generate embedding for a single text (document mode)
    /// </summary>
    Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Generate embedding for a single text with query/document mode specification
    /// </summary>
    /// <param name="text">Text to embed</param>
    /// <param name="isQuery">True for search queries, false for documents</param>
    Task<float[]> GetEmbeddingAsync(string text, bool isQuery, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Generate embeddings for multiple texts (document mode)
    /// </summary>
    Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default);
}
