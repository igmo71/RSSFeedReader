using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public class SubscriptionDto
{
    public string Url { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; }
}

public class SubscriptionService
{
    private readonly HttpClient _httpClient;

    public SubscriptionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SubscriptionDto>> GetSubscriptionsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<SubscriptionDto>>("subscriptions")
               ?? new List<SubscriptionDto>();
    }

    public async Task<SubscriptionDto> AddSubscriptionAsync(string url)
    {
        var response = await _httpClient.PostAsJsonAsync("subscriptions", new { url = url.Trim() });
        response.EnsureSuccessStatusCode();
        var subscription = await response.Content.ReadFromJsonAsync<SubscriptionDto>();
        return subscription ?? throw new InvalidOperationException("Invalid response from subscription API.");
    }
}
