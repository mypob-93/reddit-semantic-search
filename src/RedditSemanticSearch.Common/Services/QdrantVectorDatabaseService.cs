using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RedditSemanticSearch.Common.Configuration;

namespace RedditSemanticSearch.Common.Services;

/// <summary>
/// Qdrant implementation of IVectorDatabaseService
/// </summary>
public class QdrantVectorDatabaseService : IVectorDatabaseService
{
    private readonly QdrantClient _client;
    private readonly string _collectionName;

    public QdrantVectorDatabaseService(QdrantClient client, IOptions<QdrantSettings> options)
    {
        _client = client;
        _collectionName = options.Value.CollectionName;
    }

    public async Task EnsureCollectionExistsAsync(ulong vectorSize, CancellationToken cancellationToken = default)
    {
        var collections = await _client.ListCollectionsAsync(cancellationToken);
        
        if (!collections.Any(c => c == _collectionName))
        {
            await _client.CreateCollectionAsync(
                _collectionName,
                new VectorParams
                {
                    Size = vectorSize,
                    Distance = Distance.Cosine
                },
                cancellationToken: cancellationToken);
            
            Console.WriteLine($"Created collection '{_collectionName}' with vector size {vectorSize}");
        }
        else
        {
            Console.WriteLine($"Collection '{_collectionName}' already exists");
        }
    }

    public async Task UpsertAsync(
        Guid id,
        float[] embedding,
        Dictionary<string, string>? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var point = CreatePoint(id, embedding, metadata);
        await _client.UpsertAsync(_collectionName, [point], cancellationToken: cancellationToken);
    }

    public async Task UpsertBatchAsync(
        IEnumerable<VectorRecord> records,
        CancellationToken cancellationToken = default)
    {
        var points = records
            .Select(r => CreatePoint(r.Id, r.Embedding, r.Metadata))
            .ToList();

        await _client.UpsertAsync(_collectionName, points, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
        float[] queryEmbedding,
        int limit = 10,
        CancellationToken cancellationToken = default)
    {
        var results = await _client.SearchAsync(
            _collectionName,
            queryEmbedding,
            limit: (ulong)limit,
            cancellationToken: cancellationToken);

        return results.Select(r => new VectorSearchResult(
            Guid.Parse(r.Id.Uuid),
            r.Score,
            r.Payload.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.StringValue)
        )).ToList();
    }

    public async Task DeleteAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        await _client.DeleteAsync(_collectionName, ids.ToList(), cancellationToken: cancellationToken);
    }

    public async Task<ulong> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _client.CountAsync(_collectionName, cancellationToken: cancellationToken);
    }

    private static PointStruct CreatePoint(Guid id, float[] embedding, Dictionary<string, string>? metadata)
    {
        var point = new PointStruct
        {
            Id = new PointId { Uuid = id.ToString() },
            Vectors = embedding
        };

        if (metadata != null)
        {
            foreach (var kvp in metadata)
            {
                point.Payload[kvp.Key] = kvp.Value;
            }
        }

        return point;
    }
}
