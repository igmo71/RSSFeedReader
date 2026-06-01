namespace RSSFeedReader.Api.Models;

public class Subscription
{
    public string Url { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; }
}
