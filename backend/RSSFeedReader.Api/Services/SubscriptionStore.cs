using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public class SubscriptionStore
{
    private readonly List<Subscription> _subscriptions = new();
    private readonly object _lock = new();

    public IReadOnlyList<Subscription> GetAll()
    {
        lock (_lock)
        {
            return _subscriptions.ToList();
        }
    }

    public Subscription Add(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("Subscription URL cannot be empty.", nameof(url));
        }

        var subscription = new Subscription
        {
            Url = url.Trim(),
            AddedAt = DateTime.UtcNow
        };

        lock (_lock)
        {
            _subscriptions.Add(subscription);
        }

        return subscription;
    }
}
