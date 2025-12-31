using Microsoft.EntityFrameworkCore;
using RedditSemanticSearch.Common.Data;
using RedditSemanticSearch.Common.Models;

namespace RedditSemanticSearch.Common.Repositories;

public class RedditPostRepository : IRedditPostRepository
{
    private readonly AppDbContext _dbContext;

    public RedditPostRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RedditPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RedditPosts
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<RedditPost?> GetByRedditIdAsync(string redditId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RedditPosts
            .FirstOrDefaultAsync(p => p.RedditId == redditId, cancellationToken);
    }

    public async Task<bool> ExistsByRedditIdAsync(string redditId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RedditPosts
            .AnyAsync(p => p.RedditId == redditId, cancellationToken);
    }

    public async Task<List<RedditPost>> GetUnprocessedAsync(int limit, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RedditPosts
            .Where(p => !p.IsProcessed)
            .OrderBy(p => p.FetchedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(RedditPost post, CancellationToken cancellationToken = default)
    {
        await _dbContext.RedditPosts.AddAsync(post, cancellationToken);
    }

    public async Task UpdateAsync(RedditPost post, CancellationToken cancellationToken = default)
    {
        _dbContext.RedditPosts.Update(post);
        await Task.CompletedTask;
    }

    public async Task MarkAsProcessedAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        await _dbContext.RedditPosts
            .Where(p => p.Id == postId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsProcessed, true)
                .SetProperty(p => p.ProcessedAt, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task MarkAsProcessedAsync(IEnumerable<Guid> postIds, CancellationToken cancellationToken = default)
    {
        var idList = postIds.ToList();
        await _dbContext.RedditPosts
            .Where(p => idList.Contains(p.Id))
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsProcessed, true)
                .SetProperty(p => p.ProcessedAt, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
