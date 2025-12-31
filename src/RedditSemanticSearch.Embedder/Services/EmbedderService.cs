using RedditSemanticSearch.Common.Services;

namespace RedditSemanticSearch.Embedder.Services;

public class EmbedderService : IEmbedderService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorDatabaseService _vectorDbService;

    public EmbedderService(IEmbeddingService embeddingService, IVectorDatabaseService vectorDbService)
    {
        _embeddingService = embeddingService;
        _vectorDbService = vectorDbService;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        // Get a sample embedding to determine vector size
        var sampleEmbedding = await _embeddingService.GetEmbeddingAsync("test", cancellationToken);
        await _vectorDbService.EnsureCollectionExistsAsync((ulong)sampleEmbedding.Length, cancellationToken);
    }

    public async Task<Guid> EmbedAndStoreAsync(
        string text,
        Dictionary<string, string>? metadata = null,
        Guid? id = null,
        CancellationToken cancellationToken = default)
    {
        var embedding = await _embeddingService.GetEmbeddingAsync(text, cancellationToken);
        var pointId = id ?? Guid.NewGuid();
        
        var fullMetadata = metadata ?? new Dictionary<string, string>();
        fullMetadata["text"] = text;
        fullMetadata["created_at"] = DateTime.UtcNow.ToString("o");

        await _vectorDbService.UpsertAsync(pointId, embedding, fullMetadata, cancellationToken);
        
        return pointId;
    }

    public async Task<List<Guid>> EmbedAndStoreBatchAsync(
        IEnumerable<(string Text, Dictionary<string, string>? Metadata, Guid? Id)> items,
        CancellationToken cancellationToken = default)
    {
        var ids = new List<Guid>();
        var records = new List<VectorRecord>();

        foreach (var (text, metadata, id) in items)
        {
            var embedding = await _embeddingService.GetEmbeddingAsync(text, cancellationToken);
            var pointId = id ?? Guid.NewGuid();
            
            var fullMetadata = metadata ?? new Dictionary<string, string>();
            fullMetadata["text"] = text;
            fullMetadata["created_at"] = DateTime.UtcNow.ToString("o");

            records.Add(new VectorRecord(pointId, embedding, fullMetadata));
            ids.Add(pointId);
        }

        await _vectorDbService.UpsertBatchAsync(records, cancellationToken);
        
        return ids;
    }

    public async Task<IReadOnlyList<SearchResult>> SearchSimilarAsync(
        string query,
        ulong limit = 10,
        CancellationToken cancellationToken = default)
    {
        var queryEmbedding = await _embeddingService.GetEmbeddingAsync(query, isQuery: true, cancellationToken);
        var results = await _vectorDbService.SearchAsync(queryEmbedding, (int)limit, cancellationToken);

        return results.Select(r => new SearchResult
        {
            Id = r.Id,
            Score = r.Score,
            Text = r.Metadata.TryGetValue("text", out var text) ? text : string.Empty,
            Metadata = r.Metadata
        }).ToList();
    }
}
