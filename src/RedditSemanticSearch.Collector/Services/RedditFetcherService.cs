using RedditSemanticSearch.Collector.Models;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace RedditSemanticSearch.Collector.Services;

public class RedditFetcherService : IRedditFetcherService
{
    private readonly HttpClient _httpClient;

    public RedditFetcherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async IAsyncEnumerable<RedditPostData> FetchPostsAsync(
        string subreddit, 
        int count,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        string? after = null;
        int fetched = 0;
        const int pageSize = 100; // Reddit max per request

        while (fetched < count)
        {
            var limit = Math.Min(pageSize, count - fetched);
            var url = $"/r/{subreddit}/hot.json?limit={limit}";
            
            if (!string.IsNullOrEmpty(after))
                url += $"&after={after}";

            // Reddit rate limit - be nice
            await Task.Delay(1000, cancellationToken);

            var response = await _httpClient.GetFromJsonAsync<RedditApiResponse>(url, cancellationToken);
            
            if (response?.Data.Children is null || response.Data.Children.Count == 0)
                yield break;

            foreach (var child in response.Data.Children)
            {
                if (fetched >= count)
                    yield break;

                yield return child.Data;
                fetched++;
            }

            after = response.Data.After;
            
            if (string.IsNullOrEmpty(after))
                yield break;
        }
    }
}
