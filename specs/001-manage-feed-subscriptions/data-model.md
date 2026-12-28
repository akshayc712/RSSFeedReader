# Phase 1 Data Model

## Subscription

The only MVP entity is a subscription address.

| Field | Type | Required | Rules |
|---|---|---|---|
| address | string | Yes | Trimmed; absolute HTTP/HTTPS URI; host present; normalized for duplicate comparison |

**Identity**: A case-insensitive normalized address string for duplicate detection. Scheme and host
comparison follows URI normalization appropriate to .NET; the original normalized address may be
displayed.

**Lifetime**: Process lifetime only. Restarting the backend resets the collection.

**Validation**:

- Empty or whitespace-only input is rejected.
- Leading/trailing whitespace is trimmed.
- Absolute HTTP/HTTPS URIs with a host are accepted.
- Relative, unsupported-scheme, malformed, and hostless URIs are rejected.
- Duplicate normalized addresses are rejected without creating another entry.

**State**:

- Empty collection -> no subscriptions
- Address accepted -> subscription added
- Address rejected or duplicate -> collection unchanged

No persistence fields, feed item fields, timestamps, or remote feed metadata are required.
