using RedditSemanticSearch.Common.Services;

namespace RedditSemanticSearch.Embedder.Services;

public interface IEmbedderService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task<Guid> EmbedAndStoreAsync(string text, Dictionary<string, string>? metadata = null, Guid? id = null, CancellationToken cancellationToken = default);
    Task<List<Guid>> EmbedAndStoreBatchAsync(IEnumerable<(string Text, Dictionary<string, string>? Metadata, Guid? Id)> items, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SearchResult>> SearchSimilarAsync(string query, ulong limit = 10, CancellationToken cancellationToken = default);
}

public class SearchResult
{
    public Guid Id { get; set; }
    public float Score { get; set; }
    public string Text { get; set; } = string.Empty;
    public Dictionary<string, string> Metadata { get; set; } = new();
}
