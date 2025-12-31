namespace RedditSemanticSearch.Common.Configuration;

public class QdrantSettings
{
    public const string SectionName = "Qdrant";
    
    public required string Host { get; set; }
    public required int Port { get; set; }
    public required string CollectionName { get; set; }
    public string? ApiKey { get; set; }
    public bool UseHttps { get; set; }
}
