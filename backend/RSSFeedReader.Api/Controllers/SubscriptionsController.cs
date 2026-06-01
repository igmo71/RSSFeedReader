using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly SubscriptionStore _store;

    public SubscriptionsController(SubscriptionStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Subscription>> GetSubscriptions()
    {
        return Ok(_store.GetAll());
    }

    [HttpPost]
    public ActionResult<Subscription> AddSubscription([FromBody] SubscriptionRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { error = "The 'url' field is required and cannot be empty." });
        }

        var subscription = _store.Add(request.Url);
        return Created(string.Empty, subscription);
    }
}

public class SubscriptionRequest
{
    public string Url { get; set; } = string.Empty;
}
