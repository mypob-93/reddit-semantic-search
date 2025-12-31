namespace RedditSemanticSearch.Common.Models;

public class RedditPost
{
    public Guid Id { get; set; }
    public string RedditId { get; set; } = string.Empty;
    public string Subreddit { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? SelfText { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Permalink { get; set; } = string.Empty;
    public int Score { get; set; }
    public int NumComments { get; set; }
    public DateTime CreatedUtc { get; set; }
    public DateTime FetchedAt { get; set; }
    public bool IsProcessed { get; set; } = false;
    public DateTime? ProcessedAt { get; set; }
}
