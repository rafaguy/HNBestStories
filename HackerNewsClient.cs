using System.Net.Http.Json;

namespace HNBestStories;

public class HackerNewsClient
{
    private readonly HttpClient _httpclient;

    public HackerNewsClient(HttpClient httpClient)
    {
        _httpclient = httpClient;
    }

    public async Task<List<int>> GetBestStoryIdAsync(CancellationToken ct)
    {
       return await _httpclient.GetFromJsonAsync<List<int>>("beststories.json",ct)??[];

    }

    public async Task<HackerNewsItem?> GetBestStoryAsync(int id,CancellationToken ct)
    {
        return await _httpclient.GetFromJsonAsync<HackerNewsItem?>($"item/{id}.json",ct);
    }
}
