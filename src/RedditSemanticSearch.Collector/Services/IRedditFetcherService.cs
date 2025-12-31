using RedditSemanticSearch.Collector.Models;

namespace RedditSemanticSearch.Collector.Services;

public interface IRedditFetcherService
{
    IAsyncEnumerable<RedditPostData> FetchPostsAsync(string subreddit, int count, CancellationToken cancellationToken = default);
}
