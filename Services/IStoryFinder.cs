namespace HNBestStories;

public interface IStoryFinder
{
    Task<IEnumerable<Story>> FindTopBestStoriesAsync(int number,CancellationToken ct);
}
