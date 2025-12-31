namespace RedditSemanticSearch.Collector.Services;

public interface ICollectorService
{
    Task InitializeDatabaseAsync(CancellationToken cancellationToken = default);
    Task<CollectorResult> FetchAndStorePostsAsync(string subreddit, int postCount, CancellationToken cancellationToken = default);
}

public record CollectorResult(int StoredCount);
