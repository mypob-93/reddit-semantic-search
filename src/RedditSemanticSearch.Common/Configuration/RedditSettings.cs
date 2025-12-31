namespace RedditSemanticSearch.Common.Configuration;

public class RedditSettings
{
    public const string SectionName = "Reddit";
    
    public required string Subreddit { get; set; }
    public required int PostCount { get; set; }
}
