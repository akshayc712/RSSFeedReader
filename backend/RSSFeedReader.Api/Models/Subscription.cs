namespace RSSFeedReader.Api.Models;

public sealed record Subscription(string Address);

public sealed record AddSubscriptionRequest(string Address);

public sealed record ErrorResponse(string Message);
