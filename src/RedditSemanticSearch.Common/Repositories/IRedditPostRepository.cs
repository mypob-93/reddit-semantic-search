using RedditSemanticSearch.Common.Models;

namespace RedditSemanticSearch.Common.Repositories;

public interface IRedditPostRepository
{
    Task<RedditPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RedditPost?> GetByRedditIdAsync(string redditId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByRedditIdAsync(string redditId, CancellationToken cancellationToken = default);
    Task<List<RedditPost>> GetUnprocessedAsync(int limit, CancellationToken cancellationToken = default);
    Task AddAsync(RedditPost post, CancellationToken cancellationToken = default);
    Task UpdateAsync(RedditPost post, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid postId, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(IEnumerable<Guid> postIds, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
