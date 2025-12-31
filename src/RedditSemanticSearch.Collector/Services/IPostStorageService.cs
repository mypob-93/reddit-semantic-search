using RedditSemanticSearch.Collector.Models;
using RedditSemanticSearch.Common.Models;

namespace RedditSemanticSearch.Collector.Services;

public interface IPostStorageService
{
    Task<int> StorePostsAsync(IAsyncEnumerable<RedditPostData> posts, CancellationToken cancellationToken = default);
    Task<List<RedditPost>> GetUnprocessedPostsAsync(int limit, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid postId, CancellationToken cancellationToken = default);
}
