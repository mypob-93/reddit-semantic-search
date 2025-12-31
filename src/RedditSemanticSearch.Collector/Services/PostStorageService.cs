using RedditSemanticSearch.Collector.Models;
using RedditSemanticSearch.Common.Models;
using RedditSemanticSearch.Common.Repositories;

namespace RedditSemanticSearch.Collector.Services;

public class PostStorageService : IPostStorageService
{
    private readonly IRedditPostRepository _redditPostRepository;

    public PostStorageService(IRedditPostRepository redditPostRepository)
    {
        _redditPostRepository = redditPostRepository;
    }

    public async Task<int> StorePostsAsync(IAsyncEnumerable<RedditPostData> posts, CancellationToken cancellationToken = default)
    {
        int storedCount = 0;
        
        await foreach (var postData in posts.WithCancellation(cancellationToken))
        {
            // Skip if already exists
            var exists = await _redditPostRepository.ExistsByRedditIdAsync(postData.Id, cancellationToken);
            
            if (exists)
            {
                Console.WriteLine($"  [Skip] Post {postData.Id} already exists");
                continue;
            }

            var redditPost = new RedditPost
            {
                Id = Guid.NewGuid(),
                RedditId = postData.Id,
                Subreddit = postData.Subreddit,
                Title = postData.Title,
                SelfText = postData.SelfText,
                Author = postData.Author,
                Url = postData.Url,
                Permalink = postData.Permalink,
                Score = postData.Score,
                NumComments = postData.NumComments,
                CreatedUtc = DateTimeOffset.FromUnixTimeSeconds((long)postData.CreatedUtc).UtcDateTime,
                FetchedAt = DateTime.UtcNow,
                IsProcessed = false
            };

            await _redditPostRepository.AddAsync(redditPost, cancellationToken);
            storedCount++;
            
            Console.WriteLine($"  [New] {redditPost.Title[..Math.Min(60, redditPost.Title.Length)]}...");
        }

        await _redditPostRepository.SaveChangesAsync(cancellationToken);
        return storedCount;
    }

    public async Task<List<RedditPost>> GetUnprocessedPostsAsync(int limit, CancellationToken cancellationToken = default)
    {
        return await _redditPostRepository.GetUnprocessedAsync(limit, cancellationToken);
    }

    public async Task MarkAsProcessedAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        await _redditPostRepository.MarkAsProcessedAsync(postId, cancellationToken);
    }
}
