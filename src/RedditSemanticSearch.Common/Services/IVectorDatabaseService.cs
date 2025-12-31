namespace RedditSemanticSearch.Common.Services;

/// <summary>
/// Generic interface for vector database services (Qdrant, Pinecone, Milvus, Weaviate, etc.)
/// </summary>
public interface IVectorDatabaseService
{
    /// <summary>
    /// Ensure the vector collection/index exists with the specified vector size
    /// </summary>
    Task EnsureCollectionExistsAsync(ulong vectorSize, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Insert or update a single vector with metadata
    /// </summary>
    Task UpsertAsync(Guid id, float[] embedding, Dictionary<string, string>? metadata = null, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Insert or update multiple vectors with metadata in batch
    /// </summary>
    Task UpsertBatchAsync(IEnumerable<VectorRecord> records, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Search for similar vectors
    /// </summary>
    Task<IReadOnlyList<VectorSearchResult>> SearchAsync(float[] queryEmbedding, int limit = 10, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete vectors by IDs
    /// </summary>
    Task DeleteAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get the total count of vectors in the collection
    /// </summary>
    Task<ulong> CountAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Record to upsert into vector database
/// </summary>
public record VectorRecord(Guid Id, float[] Embedding, Dictionary<string, string>? Metadata = null);

/// <summary>
/// Result from vector similarity search
/// </summary>
public record VectorSearchResult(
    Guid Id,
    float Score,
    Dictionary<string, string> Metadata);
