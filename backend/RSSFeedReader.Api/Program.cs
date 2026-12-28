using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string frontendPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendPolicy, policy =>
        policy.WithOrigins("http://localhost:5213")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddOpenApi();
builder.Services.AddSingleton<SubscriptionAddressNormalizer>();
builder.Services.AddSingleton<SubscriptionStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(frontendPolicy);

app.MapGet("/api/subscriptions", (SubscriptionStore store) =>
    Results.Ok(store.GetAll()));

app.MapPost("/api/subscriptions",
    (AddSubscriptionRequest request, SubscriptionAddressNormalizer normalizer, SubscriptionStore store) =>
    {
        if (!normalizer.TryNormalize(request.Address, out var normalized, out var error))
        {
            return Results.BadRequest(new ErrorResponse(error!));
        }

        if (!store.TryAdd(normalized, out var subscription))
        {
            return Results.Json(
                new ErrorResponse("That subscription is already in the list."),
                statusCode: StatusCodes.Status409Conflict);
        }

        return Results.Created($"/api/subscriptions/{Uri.EscapeDataString(normalized)}", subscription);
    });

app.Run();
