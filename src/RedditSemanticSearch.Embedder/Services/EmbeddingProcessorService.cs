using RedditSemanticSearch.Common.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace RedditSemanticSearch.Embedder.Services;

public class EmbeddingProcessorService : IEmbeddingProcessorService
{
    private readonly IEmbedderService _embedderService;
    private readonly IRedditPostRepository _redditPostRepository;

    public EmbeddingProcessorService(
        IEmbedderService embedderService,
        IRedditPostRepository redditPostRepository)
    {
        _embedderService = embedderService;
        _redditPostRepository = redditPostRepository;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _embedderService.InitializeAsync(cancellationToken);
    }

    public async Task<int> ProcessUnprocessedPostsAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        var totalProcessed = 0;
        var processedIds = new List<Guid>();

        while (true)
        {
            var unprocessedPosts = await _redditPostRepository.GetUnprocessedAsync(batchSize, cancellationToken);

            if (unprocessedPosts.Count == 0)
            {
                Console.WriteLine("No more unprocessed posts found.");
                break;
            }

            Console.WriteLine($"Processing batch of {unprocessedPosts.Count} posts...");
            processedIds.Clear();

            foreach (var post in unprocessedPosts)
            {
                try
                {
                    var embeddingId = GenerateDeterministicGuid(post.RedditId);
                    var textToEmbed = post.Title;

                    var metadata = new Dictionary<string, string>
                    {
                        ["reddit_id"] = post.RedditId,
                        ["subreddit"] = post.Subreddit,
                        ["title"] = post.Title,
                        ["author"] = post.Author,
                        ["url"] = post.Url,
                        ["permalink"] = post.Permalink,
                        ["score"] = post.Score.ToString(),
                        ["num_comments"] = post.NumComments.ToString(),
                        ["created_utc"] = post.CreatedUtc.ToString("o")
                    };

                    await _embedderService.EmbedAndStoreAsync(textToEmbed, metadata, embeddingId, cancellationToken);

                    processedIds.Add(post.Id);
                    Console.WriteLine($"  ? [{post.Subreddit}] {post.Title[..Math.Min(60, post.Title.Length)]}...");
                    totalProcessed++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ? Error processing post {post.RedditId}: {ex.Message}");
                }
            }

            if (processedIds.Count > 0)
            {
                await _redditPostRepository.MarkAsProcessedAsync(processedIds, cancellationToken);
            }
            Console.WriteLine($"  Batch saved. Total processed: {totalProcessed}");
            Console.WriteLine();
        }

        return totalProcessed;
    }

    private static Guid GenerateDeterministicGuid(string redditId)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(redditId));
        return new Guid(hash);
    }
}
