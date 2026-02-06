using Microsoft.AspNetCore.Mvc;
namespace HNBestStories;
[ApiController]
[Route("api/[controller]")]
public class StoriesController:ControllerBase
{

    private readonly IStoryFinder _storyFinder;
    private readonly ILogger<StoriesController> _logger;

    public StoriesController(IStoryFinder storyFinder, ILogger<StoriesController> logger)
    {
        _storyFinder = storyFinder;
        _logger = logger;
    }

    [HttpGet("{number}")]
    public async Task<IActionResult> GetBestStories(int number,CancellationToken ct=default)
    {
        _logger.LogInformation("Start fecting the best stories");
        var stories = await _storyFinder.FindTopBestStoriesAsync(number,ct);
        return Ok(stories);
    }
}
