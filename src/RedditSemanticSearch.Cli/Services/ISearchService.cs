namespace RedditSemanticSearch.Cli.Services;

public interface ISearchService
{
    Task<IReadOnlyList<SearchResultItem>> SearchAsync(string query, int limit = 5, CancellationToken cancellationToken = default);
}

public record SearchResultItem(
    float Score,
    string? Title,
    string? Subreddit,
    string? Author,
    string? Url);
