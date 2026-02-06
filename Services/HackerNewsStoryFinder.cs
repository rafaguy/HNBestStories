using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualBasic;

namespace HNBestStories;

public class HackerNewsStoryFinder:IStoryFinder
{
    private readonly HackerNewsClient _client;
    private readonly IMemoryCache _cache;

    private static SemaphoreSlim _semaphore = new (10);

    public HackerNewsStoryFinder(HackerNewsClient hackerNewsClient, IMemoryCache cache)
    {
        _client = hackerNewsClient;
        _cache = cache;
    }
    public async Task<IEnumerable<Story>> FindTopBestStoriesAsync(int number,CancellationToken ct)
    {
       var ids = await _cache.GetOrCreateAsync($"beststoryid", async entry =>
       {
           entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

           return await _client.GetBestStoryIdAsync(ct);
       }) ?? [];

       var tasks = ids.Select(id=> GetStoryAsync(id,ct));

       var stories = await Task.WhenAll(tasks);

       return stories.Where(s=>s is not null).OrderByDescending(s=>s.Score).Take(number).ToList();
    }

    private Task<Story> GetStoryAsync(int id,CancellationToken ct)
    {
        return _cache.GetOrCreateAsync($"story_{id}",

        async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

            _semaphore.WaitAsync(ct);
            try
            {
                 var hnItem=  await _client.GetBestStoryAsync(id,ct);
                 if(hnItem is null)
                 {
                    return null;
                 }

                 return new Story
                 {
                     Title = hnItem.Title??"",
                     Uri  = hnItem.Url??"",
                     PostedBy = hnItem.By??"",
                     Time = DateTimeOffset.FromUnixTimeSeconds(hnItem.Time),
                     Score = hnItem.Score,
                     CommentCount= hnItem.Descendants
                 };
            }
            finally
            {
                _semaphore.Release();
            }
           
        });
    }
    
}
