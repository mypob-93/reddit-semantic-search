using RedditSemanticSearch.Common.Data;

namespace RedditSemanticSearch.Collector.Services;

public class CollectorService : ICollectorService
{
    private readonly AppDbContext _dbContext;
    private readonly IRedditFetcherService _redditFetcherService;
    private readonly IPostStorageService _postStorageService;

    public CollectorService(
        AppDbContext dbContext,
        IRedditFetcherService redditFetcherService,
        IPostStorageService postStorageService)
    {
        _dbContext = dbContext;
        _redditFetcherService = redditFetcherService;
        _postStorageService = postStorageService;
    }

    public async Task InitializeDatabaseAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }

    public async Task<CollectorResult> FetchAndStorePostsAsync(string subreddit, int postCount, CancellationToken cancellationToken = default)
    {
        var posts = _redditFetcherService.FetchPostsAsync(subreddit, postCount, cancellationToken);
        var storedCount = await _postStorageService.StorePostsAsync(posts, cancellationToken);
        
        return new CollectorResult(storedCount);
    }
}
