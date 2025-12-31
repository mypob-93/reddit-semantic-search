namespace RedditSemanticSearch.Common.Configuration;

public class OllamaSettings
{
    public const string SectionName = "Ollama";
    
    public required string BaseUrl { get; set; }
    public required string EmbeddingModel { get; set; }
}
