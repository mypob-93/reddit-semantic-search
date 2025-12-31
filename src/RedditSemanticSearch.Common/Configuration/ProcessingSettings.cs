namespace RedditSemanticSearch.Common.Configuration;

public class ProcessingSettings
{
    public const string SectionName = "Processing";
    
    public required int BatchSize { get; set; }
}
