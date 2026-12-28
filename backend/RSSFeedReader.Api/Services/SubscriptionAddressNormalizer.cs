namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionAddressNormalizer
{
    public bool TryNormalize(string? address, out string normalized, out string? error)
    {
        normalized = string.Empty;
        error = null;
        var trimmed = address?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            error = "The subscription address is required.";
            return false;
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || string.IsNullOrWhiteSpace(uri.Host))
        {
            error = "Enter a valid absolute HTTP or HTTPS feed address.";
            return false;
        }

        normalized = uri.AbsoluteUri;
        return true;
    }

    public string GetDuplicateKey(string normalizedAddress) =>
        normalizedAddress.ToLowerInvariant();
}
