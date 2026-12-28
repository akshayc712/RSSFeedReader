using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly SubscriptionAddressNormalizer _normalizer;
    private readonly object _gate = new();
    private readonly Dictionary<string, Subscription> _subscriptions = new(StringComparer.OrdinalIgnoreCase);

    public SubscriptionStore(SubscriptionAddressNormalizer normalizer)
    {
        _normalizer = normalizer;
    }

    public IReadOnlyCollection<Subscription> GetAll()
    {
        lock (_gate)
        {
            return _subscriptions.Values.ToArray();
        }
    }

    public bool TryAdd(string normalizedAddress, out Subscription subscription)
    {
        var key = _normalizer.GetDuplicateKey(normalizedAddress);
        lock (_gate)
        {
            if (_subscriptions.ContainsKey(key))
            {
                subscription = null!;
                return false;
            }

            subscription = new Subscription(normalizedAddress);
            _subscriptions.Add(key, subscription);
            return true;
        }
    }
}
