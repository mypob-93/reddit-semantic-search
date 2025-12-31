using RedditSemanticSearch.Common.Services;

namespace RedditSemanticSearch.Cli.Services;

public class SearchService : ISearchService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorDatabaseService _vectorDbService;

    public SearchService(
        IEmbeddingService embeddingService,
        IVectorDatabaseService vectorDbService)
    {
        _embeddingService = embeddingService;
        _vectorDbService = vectorDbService;
    }

    public async Task<IReadOnlyList<SearchResultItem>> SearchAsync(string query, int limit = 5, CancellationToken cancellationToken = default)
    {
        var embedding = await _embeddingService.GetEmbeddingAsync(query, isQuery: true, cancellationToken);
        
        var results = await _vectorDbService.SearchAsync(embedding, limit, cancellationToken);

        return results.Select(r => new SearchResultItem(
            r.Score,
            r.Metadata.TryGetValue("title", out var title) ? title : null,
            r.Metadata.TryGetValue("subreddit", out var subreddit) ? subreddit : null,
            r.Metadata.TryGetValue("author", out var author) ? author : null,
            r.Metadata.TryGetValue("url", out var url) ? url : null
        )).ToList();
    }
}
