namespace RedditSemanticSearch.Embedder.Services;

public interface IEmbeddingProcessorService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task<int> ProcessUnprocessedPostsAsync(int batchSize, CancellationToken cancellationToken = default);
}
