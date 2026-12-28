using System.Net;
using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed record Subscription(string Address);

public sealed record AddSubscriptionRequest(string Address);

public sealed record ErrorResponse(string Message);

public sealed class SubscriptionApiClient
{
    private readonly HttpClient _http;

    public SubscriptionApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyList<Subscription>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<Subscription>>("api/subscriptions")
            ?? [];
    }

    public async Task<(bool Success, string? Error)> AddAsync(string address)
    {
        var response = await _http.PostAsJsonAsync("api/subscriptions", new AddSubscriptionRequest(address));
        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        if (error is not null)
        {
            return (false, error.Message);
        }

        return (false, response.StatusCode == HttpStatusCode.Conflict
            ? "That subscription is already in the list."
            : "Unable to add the subscription.");
    }
}
